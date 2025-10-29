using BookAPITest.Data;
using BookAPITest.Models;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BookAPITest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookRepository bookRepository;

        public BookController(IBookRepository bookRepository)
        {
            this.bookRepository = bookRepository;
        }
        [HttpGet]
        public IEnumerable<Book> Get()
        {
            return bookRepository.GetAllBooks();
        }

        // GET api/<BookController>/5
        [HttpGet("{bookId}")]
        public Book Get(int bookId)
        {
            return bookRepository.FirstOrDefault(book => book.Id==bookId);
        }

        // POST api/<BookController>
        [HttpPost]
        public void Post([FromBody] Book newBook)
        {
            bookRepository.AddBook(newBook);
        }

        // PUT api/<BookController>/5
        [HttpPut("{bookId}")]
        public void Put(int bookId, [FromBody] Book updatedBook)
        {
            var existingBook = bookRepository.FirstOrDefault(b => b.Id == bookId);
            if (existingBook != null)
            {
                existingBook.Title = updatedBook.Title;
                existingBook.Author = updatedBook.Author;
                existingBook.YearPublished = updatedBook.YearPublished;
            }
        }

        // DELETE api/<BookController>/5
        [HttpDelete("{bookId}")]
        public void Delete(int bookId)
        {
            var bookToRemove = bookRepository.FirstOrDefault(b => b.Id == bookId);
            if (bookToRemove != null)
            {
                bookRepository.DeleteBook(bookId);
            }
        }
    }
}
