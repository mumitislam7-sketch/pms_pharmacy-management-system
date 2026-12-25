using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using PharmacyApp.Core.Models;

namespace PharmacyApp.Core.Services
{
    public class AuthService
    {
        public User Login(string username, string password)
        {
            FakeStore.SimulateLatency();
            lock (FakeStore.Sync)
            {
                string hash = FakeStore.Hash(password);
                User u = FakeStore.Users.FirstOrDefault(x =>
                    string.Equals(x.Username, (username ?? "").Trim(), StringComparison.OrdinalIgnoreCase) && x.PasswordHash == hash);
                return u == null ? null : new User { UserId = u.UserId, Username = u.Username, FullName = u.FullName, Role = u.Role };
            }
        }

        public ValidationResult RegisterCustomer(string username, string password, string fullName)
        {
            FakeStore.SimulateLatency();
            lock (FakeStore.Sync)
            {
                string name = (username ?? "").Trim();
                if (name.Length == 0 || string.IsNullOrEmpty(password) || string.IsNullOrWhiteSpace(fullName))
                    return ValidationResult.Fail("All fields are required.");
                if (FakeStore.Users.Any(u => string.Equals(u.Username, name, StringComparison.OrdinalIgnoreCase)))
                    return ValidationResult.Fail("That username is already taken.");

                FakeStore.Users.Add(new User
                {
                    UserId = FakeStore.Users.Max(u => u.UserId) + 1, Username = name,
                    PasswordHash = FakeStore.Hash(password), FullName = fullName.Trim(), Role = Role.Customer
                });
                return ValidationResult.Ok("Account created. You can sign in now.");
            }
        }
    }

    public class InventoryService
    {
        public List<Medicine> GetAll()
        {
            return Query(m => m.IsActive);
        }

        public List<Medicine> GetLowStock()
        {
            return Query(m => m.IsActive && m.IsLowStock);
        }

        public List<Medicine> GetOutOfStock()
        {
            return Query(m => m.IsActive && !m.IsInStock);
        }

        public ValidationResult AddMedicine(Medicine medicine)
        {
            FakeStore.SimulateLatency();
            lock (FakeStore.Sync)
            {
                string error = Check(medicine);
                if (error != null) return ValidationResult.Fail(error);

                Medicine copy = FakeStore.Clone(medicine);
                copy.MedicineId = FakeStore.Medicines.Max(m => m.MedicineId) + 1;
                copy.IsActive = true;
                FakeStore.Medicines.Add(copy);
                return ValidationResult.Ok("Medicine added.");
            }
        }

        public ValidationResult UpdateMedicine(Medicine medicine)
        {
            FakeStore.SimulateLatency();
            lock (FakeStore.Sync)
            {
                string error = Check(medicine);
                if (error != null) return ValidationResult.Fail(error);

                int index = FakeStore.Medicines.FindIndex(m => m.MedicineId == medicine.MedicineId);
                if (index < 0) return ValidationResult.Fail("Medicine not found.");
                FakeStore.Medicines[index] = FakeStore.Clone(medicine);
                return ValidationResult.Ok("Medicine updated.");
            }
        }

        public ValidationResult Restock(int id, int qty)
        {
            FakeStore.SimulateLatency();
            lock (FakeStore.Sync)
            {
                if (qty <= 0) return ValidationResult.Fail("Quantity must be more than zero.");
                Medicine m = FakeStore.FindMedicine(id);
                if (m == null) return ValidationResult.Fail("Medicine not found.");
                m.StockQuantity += qty;
                return ValidationResult.Ok(m.Name + " restocked.");
            }
        }

        private static List<Medicine> Query(Func<Medicine, bool> filter)
        {
            FakeStore.SimulateLatency();
            lock (FakeStore.Sync)
                return FakeStore.Medicines.Where(filter).Select(FakeStore.Clone).ToList();
        }

        private static string Check(Medicine m)
        {
            if (m == null || string.IsNullOrWhiteSpace(m.Name)) return "Medicine name is required.";
            if (m.StockQuantity < 0 || m.ReorderLevel < 0 || m.UnitPrice < 0) return "Numbers cannot be negative.";
            return null;
        }
    }

    public class PrescriptionService
    {
        public PrescriptionView Track(string trackingNumber)
        {
            FakeStore.SimulateLatency();
            lock (FakeStore.Sync)
            {
                Prescription p = FakeStore.FindPrescription(trackingNumber);
                if (p == null) return null;
                FakeStore.RefreshStatus(p);
                return new PrescriptionView
                {
                    TrackingNumber = p.TrackingNumber, PatientName = p.PatientName,
                    ExpiryDate = p.ExpiryDate, Status = p.Status,
                    Lines = p.Items.Select(i => new PrescriptionLine
                    {
                        MedicineName = i.MedicineName, PrescribedQty = i.PrescribedQty,
                        DispensedQty = i.DispensedQty, RemainingQty = i.RemainingQty
                    }).ToList()
                };
            }
        }
    }

    public class OrderService
    {
        public ValidationResult Checkout(int customerId, List<CartLine> cart, string trackingNumber)
        {
            FakeStore.SimulateLatency();
            lock (FakeStore.Sync)
            {
                User customer = FakeStore.Users.FirstOrDefault(u => u.UserId == customerId);
                if (customer == null) return ValidationResult.Fail("Customer not found.");

                ValidationResult check = Validate(cart, trackingNumber);
                if (!check.IsValid) return check;

                bool needsRx = NeedsPrescription(cart);
                Order order = Create(customer.UserId, customer.FullName, cart, needsRx ? trackingNumber : null);
                if (needsRx)
                {
                    FakeStore.Orders.Add(order);
                    return ValidationResult.Ok("Request #" + order.OrderId + " sent to the pharmacist.");
                }

                Fulfil(order);
                FakeStore.Orders.Add(order);
                return ValidationResult.Ok("Order #" + order.OrderId + " completed. Total " + Money(order.Total) + ".");
            }
        }

        public ValidationResult CounterSale(int pharmacistId, List<CartLine> cart, string trackingNumber, string walkInName)
        {
            FakeStore.SimulateLatency();
            lock (FakeStore.Sync)
            {
                if (!IsPharmacist(pharmacistId)) return ValidationResult.Fail("Only a pharmacist can do this.");

                ValidationResult check = Validate(cart, trackingNumber);
                if (!check.IsValid) return check;

                string name = string.IsNullOrWhiteSpace(walkInName) ? "Walk-in customer" : walkInName.Trim();
                Order order = Create(null, name, cart, NeedsPrescription(cart) ? trackingNumber : null);
                Fulfil(order);
                FakeStore.Orders.Add(order);
                return ValidationResult.Ok("Sale #" + order.OrderId + " completed. Total " + Money(order.Total) + ".");
            }
        }

        public List<Order> GetPendingRequests()
        {
            return Query(o => o.Status == OrderStatus.Pending, list => list.OrderBy(o => o.CreatedAt));
        }

        public ValidationResult Approve(int orderId, int pharmacistId)
        {
            FakeStore.SimulateLatency();
            lock (FakeStore.Sync)
            {
                if (!IsPharmacist(pharmacistId)) return ValidationResult.Fail("Only a pharmacist can do this.");
                Order order = FakeStore.Orders.FirstOrDefault(o => o.OrderId == orderId);
                if (order == null || order.Status != OrderStatus.Pending)
                    return ValidationResult.Fail("This request is no longer pending.");

                List<CartLine> cart = order.Items.Select(i => new CartLine(i.MedicineId, i.Quantity)).ToList();
                ValidationResult check = Validate(cart, order.TrackingNumber);
                if (!check.IsValid) return check;

                Fulfil(order);
                return ValidationResult.Ok("Request #" + order.OrderId + " approved and sold.");
            }
        }

        public ValidationResult Reject(int orderId, int pharmacistId, string reason)
        {
            FakeStore.SimulateLatency();
            lock (FakeStore.Sync)
            {
                if (!IsPharmacist(pharmacistId)) return ValidationResult.Fail("Only a pharmacist can do this.");
                if (string.IsNullOrWhiteSpace(reason)) return ValidationResult.Fail("A reason is required.");
                Order order = FakeStore.Orders.FirstOrDefault(o => o.OrderId == orderId);
                if (order == null || order.Status != OrderStatus.Pending)
                    return ValidationResult.Fail("This request is no longer pending.");

                order.Status = OrderStatus.Rejected;
                order.RejectReason = reason.Trim();
                order.ProcessedAt = DateTime.Now;
                return ValidationResult.Ok("Request #" + order.OrderId + " rejected.");
            }
        }

        public List<Order> GetOrdersByCustomer(int customerId)
        {
            return Query(o => o.CustomerId == customerId, list => list.OrderByDescending(o => o.CreatedAt));
        }

        public ValidationResult Cancel(int orderId)
        {
            FakeStore.SimulateLatency();
            lock (FakeStore.Sync)
            {
                Order order = FakeStore.Orders.FirstOrDefault(o => o.OrderId == orderId);
                if (order == null || order.Status != OrderStatus.Pending)
                    return ValidationResult.Fail("Only pending requests can be cancelled.");
                order.Status = OrderStatus.Cancelled;
                order.ProcessedAt = DateTime.Now;
                return ValidationResult.Ok("Request #" + order.OrderId + " cancelled.");
            }
        }

        public List<Order> GetSalesHistory(DateTime from, DateTime to)
        {
            DateTime end = to.Date.AddDays(1);
            return Query(o => o.Status == OrderStatus.Completed && o.ProcessedAt >= from.Date && o.ProcessedAt < end,
                list => list.OrderByDescending(o => o.ProcessedAt));
        }

        private static List<Order> Query(Func<Order, bool> filter, Func<IEnumerable<Order>, IEnumerable<Order>> sort)
        {
            FakeStore.SimulateLatency();
            lock (FakeStore.Sync)
                return sort(FakeStore.Orders.Where(filter)).Select(FakeStore.Clone).ToList();
        }

        private static bool IsPharmacist(int userId)
        {
            return FakeStore.Users.Any(u => u.UserId == userId && u.Role == Role.Pharmacist);
        }

        private static bool NeedsPrescription(List<CartLine> cart)
        {
            return cart.Any(l => FakeStore.FindMedicine(l.MedicineId).RequiresPrescription);
        }

        // The six checkout checks, in order. Must be called while holding FakeStore.Sync.
        private static ValidationResult Validate(List<CartLine> cart, string trackingNumber)
        {
            if (cart == null || cart.Count == 0) return ValidationResult.Fail("Your cart is empty.");
            if (cart.Any(l => l.Quantity <= 0)) return ValidationResult.Fail("Quantity must be more than zero.");
            if (cart.Any(l => FakeStore.FindMedicine(l.MedicineId) == null)) return ValidationResult.Fail("A medicine no longer exists.");

            var lines = cart.GroupBy(l => l.MedicineId)
                .Select(g => new { Med = FakeStore.FindMedicine(g.Key), Qty = g.Sum(l => l.Quantity) })
                .ToList();
            var rxLines = lines.Where(l => l.Med.RequiresPrescription).ToList();
            var errors = new List<string>();

            if (rxLines.Count > 0)
            {
                // 1. tracking number entered
                if (string.IsNullOrWhiteSpace(trackingNumber))
                    return ValidationResult.Fail("Enter your prescription tracking number.");
                // 2. exists
                Prescription p = FakeStore.FindPrescription(trackingNumber);
                if (p == null) return ValidationResult.Fail("Tracking number not found.");
                // 3. not fully used
                if (p.IsFullyUsed) return ValidationResult.Fail("This prescription has already been fully used.");
                // 4. not expired
                if (p.IsExpired) return ValidationResult.Fail("This prescription has expired.");
                // 5. each Rx medicine is prescribed, within the remaining quantity
                foreach (var line in rxLines)
                {
                    PrescriptionItem item = p.Items.FirstOrDefault(i => i.MedicineId == line.Med.MedicineId);
                    if (item == null) errors.Add(line.Med.Name + " is not on this prescription.");
                    else if (line.Qty > item.RemainingQty)
                        errors.Add(line.Med.Name + ": only " + item.RemainingQty + " left on this prescription.");
                }
                if (errors.Count > 0) return ValidationResult.Fail(errors);
            }

            // 6. stock and medicine expiry
            foreach (var line in lines)
            {
                if (!line.Med.IsActive) errors.Add(line.Med.Name + " is not available.");
                else if (line.Med.IsExpired) errors.Add(line.Med.Name + " has expired and cannot be sold.");
                else if (line.Qty > line.Med.StockQuantity)
                    errors.Add(line.Med.Name + ": only " + line.Med.StockQuantity + " in stock.");
            }
            return errors.Count > 0 ? ValidationResult.Fail(errors) : ValidationResult.Ok();
        }

        private static Order Create(int? customerId, string customerName, List<CartLine> cart, string tracking)
        {
            return new Order
            {
                OrderId = FakeStore.NextOrderId(), CustomerId = customerId, CustomerName = customerName,
                TrackingNumber = tracking == null ? null : tracking.Trim().ToUpperInvariant(),
                Status = OrderStatus.Pending, CreatedAt = DateTime.Now,
                Items = cart.GroupBy(l => l.MedicineId).Select(g =>
                {
                    Medicine m = FakeStore.FindMedicine(g.Key);
                    return new OrderItem { MedicineId = m.MedicineId, MedicineName = m.Name, Quantity = g.Sum(l => l.Quantity), UnitPrice = m.UnitPrice };
                }).ToList()
            };
        }

        // Deducts stock, records dispensed quantities and completes the order.
        private static void Fulfil(Order order)
        {
            Prescription p = order.TrackingNumber == null ? null : FakeStore.FindPrescription(order.TrackingNumber);
            foreach (OrderItem item in order.Items)
            {
                Medicine m = FakeStore.FindMedicine(item.MedicineId);
                m.StockQuantity -= item.Quantity;

                if (p == null || !m.RequiresPrescription) continue;
                PrescriptionItem rx = p.Items.FirstOrDefault(i => i.MedicineId == item.MedicineId);
                if (rx != null) rx.DispensedQty += item.Quantity;
            }
            if (p != null) FakeStore.RefreshStatus(p);
            order.Status = OrderStatus.Completed;
            order.ProcessedAt = DateTime.Now;
        }

        private static string Money(decimal amount)
        {
            return "Tk " + amount.ToString("#,##0.00", CultureInfo.InvariantCulture);
        }
    }
}
