using System;
using System.Collections.Generic;

namespace BookstoreApp
{
    public class ShoppingCart
    {
        private Customer _cartOwner;
        private List<Order> _orders;

        public Customer CartOwner
        {
            get { return _cartOwner; }
            set { _cartOwner = value; }
        }
        
        public List<Order> Orders
        {
            get { return _orders; }
            set { _orders = value; }
        }

        public ShoppingCart(Customer cartOwner)
        {
            this.CartOwner = cartOwner;
            this.Orders = new List<Order>();
        }

        public double CalculateTotal()
        {
            double total = 0;
            foreach(var order in Orders)
            {
                total += order.AllocatedBook.UnitPrice * order.PurchasedCopies;
            }
            return total;
        }

        public void AddOrder(Order order)
        {
            this.Orders.Add(order);
        }

        public void ViewOrders()
        {
            Console.WriteLine($"\n--- Orders for Customer {CartOwner.Name} ---");
            if (Orders.Count == 0)
            {
                Console.WriteLine("No orders in the shopping cart.");
            }
            else
            {
                foreach (var order in Orders)
                {
                    Console.WriteLine(order.ToString());
                    Console.WriteLine("-----------------------");
                }
                Console.WriteLine($"Total Cart Value: Rs. {CalculateTotal():F2}");
            }
        }
    }
}
