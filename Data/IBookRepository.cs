using BookAPITest.Models;

namespace BookAPITest.Data
{
    public interface IBookRepository
    {
        void AddBook(Book newBook);
        void DeleteBook(int bookId);
        Book FirstOrDefault(Func<Book, bool> predicate);
        IEnumerable<Book> GetAllBooks();
        Book? GetBookById(int bookId);
        void UpdateBook(int bookId, Book updatedBook);
    }
}