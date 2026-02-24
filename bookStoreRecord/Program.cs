namespace bookStoreRecord
{
    internal class Program
    {
        public record Bookstore (int Id, string Title, string Author, double Price);
        
        static void Main(string[] args)
        {
            Bookstore book1 = new Bookstore (1, "The Great Gatsby", "F. Scott Fitzgerald", 10.99);
            Bookstore book3 = new Bookstore (2, "To Kill a Mocking Bird", "Harper Lee", 8.99);
            Bookstore book2 = new Bookstore (3, "1984", "George Orwell", 9.99);

            Console.WriteLine($"Book 1: {book1}");
            Console.WriteLine($"Book 2: {book2}");
            Console.WriteLine($"Book 3: {book3}");
        }
    }
}
