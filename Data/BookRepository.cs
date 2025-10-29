using BookAPITest.Models;

namespace BookAPITest.Data
{
    public class BookRepository : IBookRepository
    {
        private readonly List<Book> books = new()
        {
            new Book { Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", YearPublished = new DateOnly(1923,01,01)},
            new Book { Id = 2, Title = "To Kill a Mockingbird", Author = "Harper Lee", YearPublished = new DateOnly(1969,01,01)},
            new Book { Id = 3, Title = "1984", Author = "George Orwell", YearPublished = new DateOnly(1985,01,01)}
        };
        public IEnumerable<Book> GetAllBooks() => books;
        public Book? GetBookById(int bookId) => books.FirstOrDefault(book => book.Id == bookId);
        public void AddBook(Book newBook) => books.Add(newBook);
        public void UpdateBook(int bookId, Book updatedBook)
        {
            var existingBook = GetBookById(bookId);
            if (existingBook != null)
            {
                existingBook.Title = updatedBook.Title;
                existingBook.Author = updatedBook.Author;
                existingBook.YearPublished = updatedBook.YearPublished;
            }
        }
        public void DeleteBook(int bookId)
        {
            var bookToRemove = GetBookById(bookId);
            if (bookToRemove != null)
            {
                books.Remove(bookToRemove);
            }
        }

        public Book FirstOrDefault(Func<Book, bool> predicate)
        {
            return books.FirstOrDefault(predicate);
        }
    }
}
