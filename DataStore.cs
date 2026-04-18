using System.Collections.Generic;

namespace BookstoreApp
{
    public class DataStore
    {
        private static DataStore _instance;

        // Arrays/Lists to store data
        public List<Customer> Customers { get; set; }
        public List<Book> Books { get; set; }
        public List<Order> Orders { get; set; }
        public List<ShoppingCart> ShoppingCarts { get; set; }

        private DataStore()
        {
            Customers = new List<Customer>();
            Books = new List<Book>();
            Orders = new List<Order>();
            ShoppingCarts = new List<ShoppingCart>();
        }

        public static DataStore GetInstance()
        {
            if (_instance == null)
            {
                _instance = new DataStore();
            }
            return _instance;
        }
    }
}
