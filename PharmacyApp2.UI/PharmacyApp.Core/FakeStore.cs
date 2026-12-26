using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using PharmacyApp.Core.Models;

namespace PharmacyApp.Core.Services
{
    // In-memory stand-in for the database. Data resets every time the app starts.
    internal static class FakeStore
    {
        public static readonly object Sync = new object();
        public static readonly List<User> Users = new List<User>();
        public static readonly List<Medicine> Medicines = new List<Medicine>();
        public static readonly List<Prescription> Prescriptions = new List<Prescription>();
        public static readonly List<Order> Orders = new List<Order>();

        private static int lastOrderId = 999;

        static FakeStore()
        {
            Seed();
        }

        public static int NextOrderId() { return ++lastOrderId; }

        public static void SimulateLatency() { Thread.Sleep(350); }

        public static string Hash(string password)
        {
            using (var sha = SHA256.Create())
                return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(password ?? "")));
        }

        public static Medicine FindMedicine(int id) { return Medicines.FirstOrDefault(m => m.MedicineId == id); }

        public static Prescription FindPrescription(string tracking)
        {
            string code = (tracking ?? "").Trim();
            return Prescriptions.FirstOrDefault(p => string.Equals(p.TrackingNumber, code, StringComparison.OrdinalIgnoreCase));
        }

        public static void RefreshStatus(Prescription p)
        {
            if (p.IsFullyUsed) p.Status = PrescriptionStatus.Completed;
            else if (p.IsExpired) p.Status = PrescriptionStatus.Expired;
            else if (p.Items.Any(i => i.DispensedQty > 0)) p.Status = PrescriptionStatus.PartiallyFilled;
            else p.Status = PrescriptionStatus.Active;
        }

        public static Medicine Clone(Medicine m)
        {
            return new Medicine
            {
                MedicineId = m.MedicineId, Name = m.Name, GenericName = m.GenericName, Category = m.Category,
                RequiresPrescription = m.RequiresPrescription, StockQuantity = m.StockQuantity,
                ReorderLevel = m.ReorderLevel, UnitPrice = m.UnitPrice, ExpiryDate = m.ExpiryDate, IsActive = m.IsActive
            };
        }

        public static Order Clone(Order o)
        {
            return new Order
            {
                OrderId = o.OrderId, CustomerId = o.CustomerId, CustomerName = o.CustomerName,
                TrackingNumber = o.TrackingNumber, Status = o.Status, RejectReason = o.RejectReason,
                CreatedAt = o.CreatedAt, ProcessedAt = o.ProcessedAt,
                Items = o.Items.Select(i => new OrderItem
                {
                    MedicineId = i.MedicineId, MedicineName = i.MedicineName, Quantity = i.Quantity, UnitPrice = i.UnitPrice
                }).ToList()
            };
        }

        private static void Seed()
        {
            Users.Add(new User { UserId = 1, Username = "customer", PasswordHash = Hash("1234"), FullName = "Nadia Rahman", Role = Role.Customer });
            Users.Add(new User { UserId = 2, Username = "pharmacist", PasswordHash = Hash("1234"), FullName = "Karim Hossain", Role = Role.Pharmacist });

            AddMed(1, "Napa 500mg", "Paracetamol", "Painkiller", false, 200, 30, 12.00m, 400);
            AddMed(2, "Ace Plus", "Paracetamol + Caffeine", "Painkiller", false, 8, 20, 25.00m, 300);
            AddMed(3, "Amoxicillin 500mg", "Amoxicillin", "Antibiotic", true, 120, 20, 8.00m, 365);
            AddMed(4, "Azithromycin 500mg", "Azithromycin", "Antibiotic", true, 9, 15, 35.00m, 250);
            AddMed(5, "Ciprofloxacin 500mg", "Ciprofloxacin", "Antibiotic", true, 0, 15, 15.00m, 200);
            AddMed(6, "Fexo 120mg", "Fexofenadine", "Antihistamine", false, 75, 15, 9.00m, 500);
            AddMed(7, "Orsaline N", "Oral rehydration salts", "Hydration", false, 300, 50, 6.00m, 600);
            AddMed(8, "Vitamin C 500mg", "Ascorbic acid", "Vitamin", false, 150, 25, 4.50m, 450);
            AddMed(9, "Neoceptin R", "Ranitidine", "Digestive", false, 5, 10, 3.00m, 180);
            AddMed(10, "Seclo 20mg", "Omeprazole", "Digestive", false, 90, 20, 7.00m, 365);
            AddMed(11, "Cefixime 200mg", "Cefixime", "Antibiotic", true, 60, 10, 45.00m, 320);
            AddMed(12, "Old Cough Syrup", "Dextromethorphan", "Other", false, 14, 5, 85.00m, -30);

            AddPrescription("RX-1001", "Nadia Rahman", 45, Item(3, 30, 20), Item(1, 10, 0));
            AddPrescription("RX-2002", "Nadia Rahman", 60, Item(4, 6, 0));
            AddPrescription("RX-3003", "Rahim Uddin", -10, Item(3, 14, 0));
            AddPrescription("RX-4004", "Salma Akter", 20, Item(11, 10, 10));

            DateTime now = DateTime.Now;
            AddOrder(1, null, OrderStatus.Completed, null, now.AddDays(-12), Line(1, 10), Line(8, 6));
            AddOrder(1, "RX-1001", OrderStatus.Completed, null, now.AddDays(-7), Line(3, 20));
            AddOrder(1, "RX-2002", OrderStatus.Rejected, "Prescription unclear", now.AddDays(-3), Line(4, 6));
            AddOrder(1, null, OrderStatus.Completed, null, now.AddDays(-1), Line(7, 5), Line(6, 4));
            AddOrder(1, "RX-1001", OrderStatus.Pending, null, now.AddHours(-2), Line(3, 5));
        }

        private static void AddMed(int id, string name, string generic, string category, bool rx,
            int stock, int reorder, decimal price, int expiresInDays)
        {
            Medicines.Add(new Medicine
            {
                MedicineId = id, Name = name, GenericName = generic, Category = category, RequiresPrescription = rx,
                StockQuantity = stock, ReorderLevel = reorder, UnitPrice = price,
                ExpiryDate = DateTime.Today.AddDays(expiresInDays), IsActive = true
            });
        }

        private static PrescriptionItem Item(int medicineId, int prescribed, int dispensed)
        {
            return new PrescriptionItem
            {
                MedicineId = medicineId, MedicineName = FindMedicine(medicineId).Name,
                PrescribedQty = prescribed, DispensedQty = dispensed
            };
        }

        private static void AddPrescription(string tracking, string patient, int validDays, params PrescriptionItem[] items)
        {
            var p = new Prescription
            {
                TrackingNumber = tracking, PatientName = patient,
                ExpiryDate = DateTime.Today.AddDays(validDays), Items = items.ToList()
            };
            RefreshStatus(p);
            Prescriptions.Add(p);
        }

        private static OrderItem Line(int medicineId, int qty)
        {
            Medicine m = FindMedicine(medicineId);
            return new OrderItem { MedicineId = m.MedicineId, MedicineName = m.Name, Quantity = qty, UnitPrice = m.UnitPrice };
        }

        private static void AddOrder(int customerId, string tracking, OrderStatus status, string reason,
            DateTime created, params OrderItem[] items)
        {
            Orders.Add(new Order
            {
                OrderId = NextOrderId(), CustomerId = customerId,
                CustomerName = Users.First(u => u.UserId == customerId).FullName,
                TrackingNumber = tracking, Status = status, RejectReason = reason, CreatedAt = created,
                ProcessedAt = status == OrderStatus.Pending ? (DateTime?)null : created,
                Items = items.ToList()
            });
        }
    }
}
