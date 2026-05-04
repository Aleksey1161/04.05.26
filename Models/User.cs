namespace ProjectBook.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; } = string.Empty;
        public string HashPassword { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public List<Book> books { get; set; } = new List<Book>();
    }
}