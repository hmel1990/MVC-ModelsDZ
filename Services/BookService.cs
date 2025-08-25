using MVC_ModelsDZ.Models;

namespace MVC_ModelsDZ.Services
{
    public class BookService
    {
        private List<Book> books;

        public BookService ()
        {
            books = new List<Book>()
            {
                new Book { Id = 1, Title = "Война и мир", Author = "Лев Толстой", Genre = "Роман", Year = 1869, Publisher = "Русский Вестник", Pages = 1225 },
                new Book { Id = 2, Title = "Преступление и наказание", Author = "Фёдор Достоевский", Genre = "Роман", Year = 1866, Publisher = "Русский Вестник", Pages = 671 },
                new Book { Id = 3, Title = "Мастер и Маргарита", Author = "Михаил Булгаков", Genre = "Роман", Year = 1967, Publisher = "Москва", Pages = 470 },
                new Book { Id = 4, Title = "Отцы и дети", Author = "Иван Тургенев", Genre = "Роман", Year = 1862, Publisher = "Русский Вестник", Pages = 340 },
                new Book { Id = 5, Title = "Евгений Онегин", Author = "Александр Пушкин", Genre = "Роман в стихах", Year = 1833, Publisher = "Москва", Pages = 224 }
            };
        }
        public IEnumerable<Book> GetBooks() => books;
        public Book GetBook(int bookId)
        {
            return books.FirstOrDefault(b => b.Id == bookId);
        }

        public void AddBook(Book book)
        {
            books.Add(book);
        }
    }
}
