using Microsoft.AspNetCore.Mvc;

namespace TaskEvaluation.Controllers
{
    [Route("api/Book")]
    [ApiController]
    public class BookController : Controller
    {
        public BookController(LibraryService libraryService)
        {
            LibraryService = libraryService;
        }

        public LibraryService LibraryService { get; }

        [HttpPost]
        public Book AddBook([FromBody] string id, [FromBody] float dailyRentalFee, [FromBody] string description)
        {
            return LibraryService.AddBook(id, dailyRentalFee, description);
        }

        [HttpPut]
        public Book UpdateBook()
        {
            throw new NotImplementedException();
        }
    }
}
