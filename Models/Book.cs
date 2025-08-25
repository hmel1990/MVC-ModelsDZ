namespace MVC_ModelsDZ.Models
{
    public class Book
    {
        public int Id { get; set; }           // Уникальный идентификатор книги
        public string Title { get; set; }     // Название книги
        public string Author { get; set; }    // Автор
        public string Genre { get; set; }     // Жанр
        public int Year { get; set; }         // Год издания
        public string Publisher { get; set; } // Издательство (опционально)
        public int Pages { get; set; }        // Кол-во страниц (опционально)
    }
}
