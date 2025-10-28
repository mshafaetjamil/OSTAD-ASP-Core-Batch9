using System;
using System.Collections.Generic;

namespace LibraryManagementSystem
{
    // ===== BASE CLASS =====
    class LibraryItem
    {
        public string Title { get; set; }
        public int ItemId { get; set; }
        public bool IsAvailable { get; set; }

        public LibraryItem(string title, int itemId, bool isAvailable = true)
        {
            Title = title;
            ItemId = itemId;
            IsAvailable = isAvailable;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"ID: {ItemId} | Title: {Title} | Available: {(IsAvailable ? "Yes" : "No")}");
        }
    }

    // ===== DERIVED CLASS: BOOK =====
    class Book : LibraryItem
    {
        public string Author { get; set; }

        public Book(string title, int itemId, string author, bool isAvailable = true)
            : base(title, itemId, isAvailable)
        {
            Author = author;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"[Book] ID: {ItemId} | Title: {Title} | Author: {Author} | Available: {(IsAvailable ? "Yes" : "No")}");
        }
    }

    // ===== DERIVED CLASS: MAGAZINE =====
    class Magazine : LibraryItem
    {
        public int IssueNumber { get; set; }

        public Magazine(string title, int itemId, int issueNumber, bool isAvailable = true)
            : base(title, itemId, isAvailable)
        {
            IssueNumber = issueNumber;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"[Magazine] ID: {ItemId} | Title: {Title} | Issue: {IssueNumber} | Available: {(IsAvailable ? "Yes" : "No")}");
        }
    }

    // ===== MAIN PROGRAM =====
    class Program
    {
        static List<LibraryItem> libraryItems = new List<LibraryItem>();
        static int nextId = 1;

        static void Main(string[] args)
        {
            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("=== LIBRARY MANAGEMENT SYSTEM ===");
                Console.WriteLine("1. Add Book");
                Console.WriteLine("2. Add Magazine");
                Console.WriteLine("3. View All Items");
                Console.WriteLine("4. Borrow Item");
                Console.WriteLine("5. Return Item");
                Console.WriteLine("6. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();
                Console.Clear();

                switch (choice)
                {
                    case "1":
                        AddBook();
                        break;
                    case "2":
                        AddMagazine();
                        break;
                    case "3":
                        ViewAllItems();
                        break;
                    case "4":
                        BorrowItem();
                        break;
                    case "5":
                        ReturnItem();
                        break;
                    case "6":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nPress any key to return to menu...");
                    Console.ReadKey();
                }
            }

            Console.WriteLine("Goodbye!");
        }

        // ===== METHODS =====
        static void AddBook()
        {
            Console.Write("Enter book title: ");
            string title = Console.ReadLine();

            Console.Write("Enter author name: ");
            string author = Console.ReadLine();

            libraryItems.Add(new Book(title, nextId++, author));
            Console.WriteLine("✅ Book added successfully!");
        }

        static void AddMagazine()
        {
            Console.Write("Enter magazine title: ");
            string title = Console.ReadLine();

            Console.Write("Enter issue number: ");
            int issue = int.Parse(Console.ReadLine());

            libraryItems.Add(new Magazine(title, nextId++, issue));
            Console.WriteLine("✅ Magazine added successfully!");
        }

        static void ViewAllItems()
        {
            if (libraryItems.Count == 0)
            {
                Console.WriteLine("No items in the library yet.");
                return;
            }

            Console.WriteLine("=== Library Items ===");
            foreach (var item in libraryItems)
            {
                item.DisplayInfo();
            }
        }

        static void BorrowItem()
        {
            Console.Write("Enter Item ID to borrow: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var item = libraryItems.Find(x => x.ItemId == id);
                if (item == null)
                {
                    Console.WriteLine("❌ Item not found.");
                }
                else if (!item.IsAvailable)
                {
                    Console.WriteLine("❌ Item is already borrowed.");
                }
                else
                {
                    item.IsAvailable = false;
                    Console.WriteLine($"✅ You borrowed '{item.Title}' successfully!");
                }
            }
            else
            {
                Console.WriteLine("Invalid ID input.");
            }
        }

        static void ReturnItem()
        {
            Console.Write("Enter Item ID to return: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var item = libraryItems.Find(x => x.ItemId == id);
                if (item == null)
                {
                    Console.WriteLine("❌ Item not found.");
                }
                else if (item.IsAvailable)
                {
                    Console.WriteLine("❌ Item is already available.");
                }
                else
                {
                    item.IsAvailable = true;
                    Console.WriteLine($"✅ You returned '{item.Title}' successfully!");
                }
            }
            else
            {
                Console.WriteLine("Invalid ID input.");
            }
        }
    }
}