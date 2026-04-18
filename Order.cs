using System;

namespace BookstoreApp
{
    public class Order
    {
        private int _purchasedCopies;
        private Book _allocatedBook;

        public int PurchasedCopies
        {
            get { return _purchasedCopies; }
            set { _purchasedCopies = value; }
        }
        
        public Book AllocatedBook
        {
            get { return _allocatedBook; }
            set { _allocatedBook = value; }
        }

        public Order(Book allocatedBook, int purchasedCopies)
        {
            this.AllocatedBook = allocatedBook;
            this.PurchasedCopies = purchasedCopies;
        }

        public override string ToString()
        {
            return $"ISBN: {AllocatedBook.ISBN}\nName: {AllocatedBook.Name}\nUnit Price: Rs. {AllocatedBook.UnitPrice:F2}\nAvailable Copies: {AllocatedBook.AvailableCopies}\nPurchased Copies: {PurchasedCopies}";
        }
    }
}
