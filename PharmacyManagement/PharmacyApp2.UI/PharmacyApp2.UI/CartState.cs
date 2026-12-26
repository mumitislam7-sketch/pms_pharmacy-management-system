using System.Collections.Generic;
using System.Linq;
using PharmacyApp.Core.Models;

namespace PharmacyApp.UI
{
    public static class CartState
    {
        public static List<(Medicine Med, int Qty)> Lines { get; } = new List<(Medicine Med, int Qty)>();

        public static void Add(Medicine med, int qty)
        {
            int i = IndexOf(med.MedicineId);
            if (i < 0) Lines.Add((med, qty));
            else Lines[i] = (med, Lines[i].Qty + qty);
        }

        public static void SetQty(int id, int qty)
        {
            int i = IndexOf(id);
            if (i < 0) return;
            if (qty <= 0) Lines.RemoveAt(i);
            else Lines[i] = (Lines[i].Med, qty);
        }

        public static void Remove(int id)
        {
            Lines.RemoveAll(l => l.Med.MedicineId == id);
        }

        public static void Clear()
        {
            Lines.Clear();
        }

        public static bool NeedsPrescription
        {
            get { return Lines.Any(l => l.Med.RequiresPrescription); }
        }

        public static decimal Total
        {
            get { return Lines.Sum(l => l.Med.UnitPrice * l.Qty); }
        }

        public static List<CartLine> ToCartLines()
        {
            return Lines.Select(l => new CartLine(l.Med.MedicineId, l.Qty)).ToList();
        }

        private static int IndexOf(int id)
        {
            return Lines.FindIndex(l => l.Med.MedicineId == id);
        }
    }
}
