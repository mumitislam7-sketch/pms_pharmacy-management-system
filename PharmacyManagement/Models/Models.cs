using System;
using System.Collections.Generic;
using System.Linq;

namespace PharmacyApp.Core.Models
{
    public enum Role { Customer, Pharmacist, Admin }
    public enum PrescriptionStatus { Active, PartiallyFilled, Completed, Expired }
    public enum OrderStatus { Pending, Completed, Rejected, Cancelled }

    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string FullName { get; set; }
        public Role Role { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class Medicine
    {
        public int MedicineId { get; set; }
        public string Name { get; set; }
        public string GenericName { get; set; }
        public string Category { get; set; }
        public bool IsAntibiotic { get; set; }
        public int StockQuantity { get; set; }
        public int ReorderLevel { get; set; }
        public decimal UnitPrice { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsActive { get; set; }

        public bool IsInStock { get { return StockQuantity > 0; } }
        public bool IsLowStock { get { return StockQuantity > 0 && StockQuantity <= ReorderLevel; } }
        public bool IsExpired { get { return ExpiryDate.Date < DateTime.Today; } }
    }

    public class PrescriptionItem
    {
        public int MedicineId { get; set; }
        public string MedicineName { get; set; }
        public int PrescribedQty { get; set; }
        public int DispensedQty { get; set; }
        public int RemainingQty { get { return Math.Max(0, PrescribedQty - DispensedQty); } }
    }

    public class Prescription
    {
        public Prescription() { Items = new List<PrescriptionItem>(); }

        public string TrackingNumber { get; set; }
        public string PatientName { get; set; }
        public DateTime ExpiryDate { get; set; }
        public PrescriptionStatus Status { get; set; }
        public List<PrescriptionItem> Items { get; set; }

        public bool IsExpired { get { return ExpiryDate.Date < DateTime.Today; } }
        public bool IsFullyUsed { get { return Items.Count > 0 && Items.All(i => i.RemainingQty == 0); } }
    }

    public class CartLine
    {
        public CartLine() { }
        public CartLine(int medicineId, int quantity) { MedicineId = medicineId; Quantity = quantity; }

        public int MedicineId { get; set; }
        public int Quantity { get; set; }
    }

    public class OrderItem
    {
        public int MedicineId { get; set; }
        public string MedicineName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get { return Quantity * UnitPrice; } }
    }

    public class Order
    {
        public Order() { Items = new List<OrderItem>(); }

        public int OrderId { get; set; }
        public int? CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string TrackingNumber { get; set; }
        public OrderStatus Status { get; set; }
        public string RejectReason { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ProcessedAt { get; set; }
        public List<OrderItem> Items { get; set; }
        public decimal Total { get { return Items.Sum(i => i.LineTotal); } }
    }

    public class PrescriptionLine
    {
        public string MedicineName { get; set; }
        public int PrescribedQty { get; set; }
        public int DispensedQty { get; set; }
        public int RemainingQty { get; set; }
    }

    public class PrescriptionView
    {
        public PrescriptionView() { Lines = new List<PrescriptionLine>(); }

        public string TrackingNumber { get; set; }
        public string PatientName { get; set; }
        public DateTime ExpiryDate { get; set; }
        public PrescriptionStatus Status { get; set; }
        public List<PrescriptionLine> Lines { get; set; }
    }

    public class ValidationResult
    {
        public ValidationResult() { Errors = new List<string>(); }

        public bool IsValid { get; set; }
        public string Message { get; set; }
        public List<string> Errors { get; set; }

        public static ValidationResult Ok(string msg = null)
        {
            return new ValidationResult { IsValid = true, Message = msg };
        }

        public static ValidationResult Fail(string error)
        {
            return Fail(new List<string> { error });
        }

        public static ValidationResult Fail(List<string> errors)
        {
            return new ValidationResult { IsValid = false, Errors = errors, Message = string.Join(" ", errors) };
        }
    }
}
