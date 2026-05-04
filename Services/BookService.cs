using Microsoft.EntityFrameworkCore;
using ProjectBook.Data;
using ProjectBook.Models;

namespace ProjectBook.Services
{
    public class BookService : IBookService
    {
        private readonly AppDbContext _context;
        public BookService(AppDbContext context)
        {
            _context = context;
        }
        public List<Book> GetAllBooks()
        {
            return _context.Books
                .Include(p => p.Author)
                .OrderByDescending(p => p.CreatedAt)
                .ThenByDescending(p => p.Id)
                .ToList();
        }
        public List<Book> GetBookByAuthorId(int authorId)
        {
            return _context.Books
                .Include(p => p.Author)
                .Where(p => p.AuthorId == authorId)
                .OrderByDescending(p => p.CreatedAt)
                .ThenByDescending(p => p.Id)
                .ToList();
        }
        public Book? GetBookById(int id)
        {
            return _context.Books
                .Include(p => p.Author)
                .FirstOrDefault(p => p.Id == id);
        }
        public void AddBook(Book book)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
        }
        public void UpdateBook(Book book)
        {
            _context.Books.Update(book);
            _context.SaveChanges();
        }
        public void DeleteBook(Book book)
        {
            _context.Books.Remove(book);
            _context.SaveChanges();
        }
        public bool BookExists(int id)
        {
            return _context.Books.Any(p => p.Id == id);
        }
    }
}