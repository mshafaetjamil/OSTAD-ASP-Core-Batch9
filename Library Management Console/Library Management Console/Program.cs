using System;

namespace LibraryManagementSystem
{
    //Base class
    class LibraryItem
    {
        public string Title { get; set; }
        public int ItemId { get; set; }
        public bool IsAvailable { get; set; }

        // Constructor
        public LibraryItem(string title, int itemId, bool isAvailable = true)
        {
            Title = title;
            ItemId = itemId;
            IsAvailable = isAvailable;
        }

        // Virtual method
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Item ID: {ItemId}");
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Available: {(IsAvailable ? "Yes" : "No")}");
        }
    }

    //Derived class: Book
    class Book : LibraryItem
    {
        public string Author { get; set; }

        // Constructor (calls base class constructor)
        public Book(string title, int itemId, string author, bool isAvailable = true)
            : base(title, itemId, isAvailable)
        {
            Author = author;
        }

        // Override DisplayInfo
        public override void DisplayInfo()
        {
            base.DisplayInfo(); // call parent method
            Console.WriteLine($"Author: {Author}");
            Console.WriteLine("------------------------------");
        }
    }

    // Derived class: Magazine
    class Magazine : LibraryItem
    {
        public int IssueNumber { get; set; }

        // Constructor
        public Magazine(string title, int itemId, int issueNumber, bool isAvailable = true)
            : base(title, itemId, isAvailable)
        {
            IssueNumber = issueNumber;
        }

        // Override DisplayInfo
        public override void DisplayInfo()
        {
            base.DisplayInfo(); // call parent method
            Console.WriteLine($"Issue Number: {IssueNumber}");
            Console.WriteLine("------------------------------");
        }
    }

    // Main Program
    class Program
    {
        static void Main(string[] args)
        {
            // Create 2 Book objects
            Book book1 = new Book("The Great Gatsby", 101, "F. Scott Fitzgerald");
            Book book2 = new Book("To Kill a Mockingbird", 102, "Harper Lee");

            // Create 1 Magazine object
            Magazine magazine1 = new Magazine("National Geographic", 201, 45);

            // Display all items
            Console.WriteLine("=== Library Items ===");
            book1.DisplayInfo();
            book2.DisplayInfo();
            magazine1.DisplayInfo();

            // Demonstrate borrowing
            Console.WriteLine("Borrowing 'The Great Gatsby'...");
            book1.IsAvailable = false;

            // Display updated status
            Console.WriteLine("\n=== Updated Item Status ===");
            book1.DisplayInfo();
            book2.DisplayInfo();
            magazine1.DisplayInfo();

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}