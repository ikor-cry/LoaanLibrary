using LoaanLibrary;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoanLibraryApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReaderController : ControllerBase
    {
        LoanBookContext db;

        public ReaderController(LoanBookContext _db)
        {
            db = _db;
        }

        [HttpGet]
        public IActionResult GetAll()
        {

            var books = db.Readers.ToList();



            return Ok(books); // 204: без тела ответа
        }

    }
}
