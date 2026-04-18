using System;

namespace BookstoreApp
{
    public class Physical_Book : Book
    {
        private double _shippingWeight;

        public double ShippingWeight
        {
            get { return _shippingWeight; }
            set { _shippingWeight = value; }
        }

        public Physical_Book(string isbn, string name, double unitPrice, int availableCopies, double shippingWeight) 
            : base(isbn, name, unitPrice, availableCopies)
        {
            this.ShippingWeight = shippingWeight;
        }

        public double CalculateTotalSize(int purchasedQ, double shippingWeight)
        {
            return purchasedQ * shippingWeight;
        }
        
        public override string ToString()
        {
            return base.ToString() + $"\nShipping Weight: {ShippingWeight} kg\nType: Physical Book";
        }
    }
}
