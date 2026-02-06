using Microsoft.AspNetCore.Mvc;

namespace TaskEvaluation.Controllers
{
    [Route("api/Rental")]
    [ApiController]
    public class RentalController : ControllerBase
    {
        public RentalController(LibraryService libraryService)
        {
            LibraryService = libraryService;
        }

        public LibraryService LibraryService { get; }

        [HttpPost]
        public string RentBook([FromBody]string bookId, [FromBody] DateTime loanDate, [FromBody] DateTime dueDate, [FromBody] string memberType)
        {
            return LibraryService.AddRental(bookId, loanDate, dueDate, memberType);
        }

        [HttpDelete]
        public void ReturnBook([FromQuery]int rentalId)
        {
            throw new NotImplementedException();
        }
    }
}
