using System.Diagnostics;
using BookApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var books = new List<Book>
            {
                new Book { Id = 1, Title = "The Hobbit", Author = "J.R.R. Tolkien" },
                new Book { Id = 2, Title = "1984", Author = "George Orwell" },
                new Book { Id = 3, Title = "To Kill a Mockingbird", Author = "Harper Lee" }
            };

            return View(books);
        }
    }
}
