using System;

namespace BookstoreApp
{
    public abstract class Book
    {
        private string _isbn;
        private string _name;
        protected double _unitPrice; // # unitPrice in UML
        protected int _availableCopies; // # availbleCopies in UML

        public string ISBN
        {
            get { return _isbn; }
            set { _isbn = value; }
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public double UnitPrice
        {
            get { return _unitPrice; }
            set
            {
                if (value <= 0.0)
                {
                    throw new ArgumentException("Unit price should be greater than 0.0.");
                }
                _unitPrice = value;
            }
        }

        public int AvailableCopies
        {
            get { return _availableCopies; }
            set
            {
                if (value <= 0) // Should be greater than 0 as per prompt, but maybe allow 0 when sold out? Prompt says: "availableCopies should be greater than 0." for setter validation.
                {
                    throw new ArgumentException("Available copies should be greater than 0.");
                }
                _availableCopies = value;
            }
        }

        // One-parameter constructor
        public Book(string isbn)
        {
            this.ISBN = isbn;
            this._name = "Undefined"; // Avoiding property if it triggers validation
            this._unitPrice = 0.0; // Prompt: default values: name = "Undefined", unitPrice = 0.0, availableCopies = 0. But setter restricts unitPrice > 0 and availableCopies > 0. So we set fields directly to bypass validation for defaults.
            this._availableCopies = 0;
        }

        // All-parameter constructor
        public Book(string isbn, string name, double unitPrice, int availableCopies) : this(isbn)
        {
            this.Name = name;
            this.UnitPrice = unitPrice;
            this.AvailableCopies = availableCopies;
        }

        public override string ToString()
        {
            return $"ISBN: {ISBN}\nName: {Name}\nUnit Price: Rs. {UnitPrice:F2}\nAvailable Copies: {AvailableCopies}";
        }

        public void updateQuantity(int purchasedQ)
        {
            if (purchasedQ < 0)
            {
                throw new ArgumentException("Purchased quantity cannot be negative.");
            }
            if (_availableCopies - purchasedQ < 0)
            {
                throw new InvalidOperationException("Not enough available copies.");
            }
            
            // Cannot use property here if setter strictly enforces value > 0 and remaining quantity goes to 0
            _availableCopies -= purchasedQ; 
        }
    }
}
