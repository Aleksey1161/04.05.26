namespace ProjectBook.Models
{
    public class Book
    {       
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int YearPublication { get; set; }
        public string Genre { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Будет прочитано";//читаю //прочитал
        public int AuthorId { get; set; }
        public User? Author { get; set; }
    }
}
