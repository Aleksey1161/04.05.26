using ProjectBook.Models;

namespace ProjectBook.Services
{
    public interface IBookService
    {
        List<Book> GetAllBooks();
        List<Book> GetBookByAuthorId(int authorId);
        Book? GetBookById(int auhorId);
        void AddBook(Book book);
        void UpdateBook(Book book);
        void DeleteBook(Book book);
        bool BookExists(int id);
    }
}