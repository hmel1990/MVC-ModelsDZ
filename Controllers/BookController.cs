using System.Numerics;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using MVC_ModelsDZ.Services;
using MVC_ModelsDZ.ViewModels;
using MVC_ModelsDZ.Models;

namespace MVC_ModelsDZ.Controllers

{
    public class BookController:Controller
    {
        public BookService _bookService;
        public BookController(BookService bookService)
        {
            _bookService = bookService;
        }

        private List<BookViewModel> GetListBooks()
        {
            List<BookViewModel> listBooks = _bookService.GetBooks().Select(b => new BookViewModel
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author
            }).ToList();

            return listBooks;
        }



        public IActionResult Index()
        {
            var books = GetListBooks();

            return View(books);
        }

        public IActionResult Add()
        {
            ViewBag.Books = GetListBooks();

            return View(new BookViewModel());
        }

        [HttpPost]
        public IActionResult Add(BookViewModel book)
        {
            if (ModelState.IsValid)
            {
                _bookService.AddBook(new Book
                {
                    Id = book.Id,
                    Title = book.Title,
                    Author = book.Title
                });
                return RedirectToAction(nameof(Index));
            }
            else
            {
                var st = new StringBuilder();
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    st.AppendLine(error.ErrorMessage + "<br/>");
                }

                book.Errors = st.ToString();
                ViewBag.Books = GetListBooks();
                return View(book);
            }


        }
    }
}
