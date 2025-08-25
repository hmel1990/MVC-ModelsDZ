namespace MVC_ModelsDZ.ViewModels
{
    public class BookViewModel
    {
        public int Id { get; set; }           // Уникальный идентификатор книги
        public string Title { get; set; }     // Название книги
        public string Author { get; set; }    // Автор

        public string? Errors { get; set; }    // Ошибки 
    }
}
