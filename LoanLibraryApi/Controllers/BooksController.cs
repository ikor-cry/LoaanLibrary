using LoaanLibrary;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoanLibraryApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {

        LoanBookContext db;

        public BooksController(LoanBookContext _db) 
        { 
            db = _db;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            
            var books = db.Bookss.ToList();
            

           
            return Ok(books);
        }
    }
}
