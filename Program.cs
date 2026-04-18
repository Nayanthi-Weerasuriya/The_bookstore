using System;

namespace BookstoreApp
{
    class Program
    {
        static void Main(string[] args)
        {
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n--- Bookstore Menu ---");
                Console.WriteLine("1- Register Customer");
                Console.WriteLine("2- Create a Shopping Cart for Registered Customer");
                Console.WriteLine("3- Add Book");
                Console.WriteLine("4- Add Order to Shopping Cart");
                Console.WriteLine("5- Customer can view Orders in the Shopping Cart");
                Console.WriteLine("6- Exit");
                Console.Write("Select an option: ");
                
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        RegisterCustomer();
                        break;
                    case "2":
                        CreateShoppingCart();
                        break;
                    case "3":
                        AddBook();
                        break;
                    case "4":
                        AddOrderToCart();
                        break;
                    case "5":
                        ViewOrders();
                        break;
                    case "6":
                        exit = true;
                        Console.WriteLine("Exiting program...");
                        break;
                    default:
                        Console.WriteLine("Invalid option. Try again.");
                        break;
                }
            }
        }

        static void RegisterCustomer()
        {
            Console.Write("Enter NIC: ");
            string nic = Console.ReadLine();

            var dataStore = DataStore.GetInstance();
            var existingCustomer = dataStore.Customers.Find(c => c.NIC == nic);
            if (existingCustomer != null)
            {
                Console.WriteLine("Error: A customer with this NIC already exists.");
                return;
            }

            Console.Write("Enter Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter Address: ");
            string address = Console.ReadLine();
            Console.Write("Enter Contact No: ");
            string contact = Console.ReadLine();

            Customer newCustomer = new Customer(nic, name, address, contact);
            dataStore.Customers.Add(newCustomer);
            Console.WriteLine("Customer registered successfully.");
        }

        static void CreateShoppingCart()
        {
            Console.Write("Enter Customer NIC: ");
            string nic = Console.ReadLine();

            var dataStore = DataStore.GetInstance();
            Customer customer = dataStore.Customers.Find(c => c.NIC == nic);

            if (customer == null)
            {
                Console.WriteLine("Error: Customer not found.");
                return;
            }

            var existingCart = dataStore.ShoppingCarts.Find(cart => cart.CartOwner.NIC == nic);
            if (existingCart != null)
            {
                Console.WriteLine("Error: This customer already has a shopping cart.");
                return;
            }

            ShoppingCart cart = new ShoppingCart(customer);
            dataStore.ShoppingCarts.Add(cart);
            Console.WriteLine("Shopping cart created successfully.");
        }

        static void AddBook()
        {
            Console.Write("Enter Book Type (Physical/Ebook): ");
            string type = Console.ReadLine();
            
            Console.Write("Enter ISBN: ");
            string isbn = Console.ReadLine();

            var dataStore = DataStore.GetInstance();
            var existingBook = dataStore.Books.Find(b => b.ISBN == isbn);
            if (existingBook != null)
            {
                Console.WriteLine("Error: A book with this ISBN already exists.");
                return;
            }

            Console.Write("Enter Book Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Unit Price: ");
            if (!double.TryParse(Console.ReadLine(), out double price) || price <= 0)
            {
                Console.WriteLine("Invalid price.");
                return;
            }

            Console.Write("Enter Available Copies: ");
            if (!int.TryParse(Console.ReadLine(), out int copies) || copies <= 0)
            {
                Console.WriteLine("Invalid copies.");
                return;
            }

            Book newBook = null;

            if (type.ToLower() == "physical")
            {
                Console.Write("Enter Shipping Weight: ");
                if (!double.TryParse(Console.ReadLine(), out double weight))
                {
                    Console.WriteLine("Invalid weight.");
                    return;
                }
                newBook = BookFactory.CreateBook(type, isbn, name, price, copies, weight);
            }
            else if (type.ToLower() == "ebook")
            {
                Console.Write("Enter File Size (MB): ");
                if (!double.TryParse(Console.ReadLine(), out double sizeMb))
                {
                    Console.WriteLine("Invalid size.");
                    return;
                }
                newBook = BookFactory.CreateBook(type, isbn, name, price, copies, sizeMb);
            }
            else
            {
                Console.WriteLine("Invalid book type. Must be Physical or Ebook.");
                return;
            }

            if (newBook != null)
            {
                dataStore.Books.Add(newBook);
                Console.WriteLine("Book added successfully.");
            }
        }

        static void AddOrderToCart()
        {
            var dataStore = DataStore.GetInstance();

            Console.Write("Enter Customer NIC: ");
            string nic = Console.ReadLine();

            ShoppingCart cart = dataStore.ShoppingCarts.Find(c => c.CartOwner.NIC == nic);
            if (cart == null)
            {
                Console.WriteLine("Error: Shopping cart not found for this customer.");
                return;
            }

            Console.Write("Enter Book ISBN: ");
            string isbn = Console.ReadLine();

            Book book = dataStore.Books.Find(b => b.ISBN == isbn);
            if (book == null)
            {
                Console.WriteLine("Error: Book not found.");
                return;
            }

            Console.Write("Enter Number of Copies: ");
            if (!int.TryParse(Console.ReadLine(), out int copies) || copies <= 0)
            {
                Console.WriteLine("Invalid quantity.");
                return;
            }

            try
            {
                book.updateQuantity(copies);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return;
            }

            Order newOrder = new Order(book, copies);
            dataStore.Orders.Add(newOrder); 
            cart.Orders.Add(newOrder);
            Console.WriteLine("Order added to shopping cart successfully.");
        }

        static void ViewOrders()
        {
            var dataStore = DataStore.GetInstance();

            Console.Write("Enter Customer NIC: ");
            string nic = Console.ReadLine();

            ShoppingCart cart = dataStore.ShoppingCarts.Find(c => c.CartOwner.NIC == nic);
            if (cart == null)
            {
                Console.WriteLine("Error: Shopping cart not found for this customer.");
                return;
            }

            Console.WriteLine($"\n--- Orders for Customer {cart.CartOwner.Name} ---");
            if (cart.Orders.Count == 0)
            {
                Console.WriteLine("No orders in the shopping cart.");
            }
            else
            {
                foreach (var order in cart.Orders)
                {
                    Console.WriteLine(order.ToString());
                    Console.WriteLine("-----------------------");
                }
                Console.WriteLine($"Total Cart Value: Rs. {cart.CalculateTotal():F2}");
            }
        }
    }
}
