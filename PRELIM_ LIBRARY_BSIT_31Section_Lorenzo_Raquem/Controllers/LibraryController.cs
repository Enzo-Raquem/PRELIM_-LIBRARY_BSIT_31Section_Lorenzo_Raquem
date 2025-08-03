using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using PRELIM_LIBRARY_BSIT_31Section_Lorenzo_Raquem.Models;

namespace PRELIM_LIBRARY_BSIT_31Section_Lorenzo_Raquem.Controllers
{
    public class LibraryController : Controller
    {
        private static readonly Library library = new Library
        {
            Id = 1,
            Location = "Main Campus Library",
            ListOfBooks = new List<Book>()
        };

        private static readonly List<User> users = new();
        private static readonly List<Author> authors = new();

        public IActionResult Index()
        {
            return View(library.ListOfBooks);
        }

        [HttpPost]
        public IActionResult AddBook(string title, string isbn, string genre, int authorId)
        {
            var author = authors.FirstOrDefault(a => a.Id == authorId);
            if (author == null)
            {
                TempData["Error"] = "❌ Author not found. Please seed data or use a valid Author ID.";
                return RedirectToAction("Index");
            }

            var book = new Book
            {
                Id = library.ListOfBooks.Count + 1,
                Title = title,
                ISBN = isbn,
                Genre = genre,
                AuthorId = authorId,
                Author = author,
                IsAvailable = true
            };

            library.ListOfBooks.Add(book);
            author.Books.Add(book);

            TempData["Success"] = $"✅ Book '{title}' added successfully!";
            return RedirectToAction("Index");
        }

    }
}
