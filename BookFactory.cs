namespace BookstoreApp
{
    public class BookFactory
    {
        public static Book CreateBook(string type, string isbn, string name, double unitPrice, int availableCopies, double weightOrSize)
        {
            if (type.ToLower() == "physical")
            {
                return new Physical_Book(isbn, name, unitPrice, availableCopies, weightOrSize);
            }
            else if (type.ToLower() == "ebook")
            {
                return new E_Book(isbn, name, unitPrice, availableCopies, (int)weightOrSize);
            }
            return null;
        }
    }
}
