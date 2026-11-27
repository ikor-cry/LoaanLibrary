using LoaanLibrary;
using LoaanLibrary.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace LoanLibraryApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoansController : ControllerBase
    {
        LoanBookContext db;

        public LoansController(LoanBookContext _db)
        {
            db = _db;
        }
        [HttpGet]
        public IActionResult GetAllLoans([FromQuery] string? b)
        {
            var list = db.Loanss.Include(s => s.Book).Include(s => s.Reader).ToList();
            if(b != null)
            {
                list = list.Where(s=>s.Book.Title.Contains(b)).ToList();
            }
            return Ok(new ApiResponse<List<Loans>>
            {
                Success = true,
                Message = "Всё хорошо",
                Data = list
            });
        }
        [HttpPost]
        public IActionResult AddLoans([FromBody] Loans l)
        {
            try
            {
                db.Loanss.Add(l);
                db.SaveChanges();

                return Ok(new ApiResponse<Loans>
                {
                    Success = true,
                    Message = "Всё круто",
                    Data = l
                });
            }
            catch
            {
                return StatusCode(505, new ApiResponse<Loans>
                {
                    Success = false,
                    Message = "Всё не круто",
                    Data = null
                });
            }
        }

        [HttpPut]
        public IActionResult UpdateLoans([FromBody] Loans l)
        {

            Console.WriteLine("fdfdfdfdfdfdfdfdfdfdfdfd");
           // try
            //{
                var q = db.Loanss.FirstOrDefault(s => s.LoansId == l.LoansId);
                if (q == null)
                {
                    return NotFound(new ApiResponse<Loans>
                    {
                        Success = false,
                        Message = "Не получилось",
                        Data = null
                    });
                }
                q.BooksId = l.BooksId;
                q.ReaderId = l.ReaderId;
                q.Status = l.Status;
                q.ReturnDate = l.ReturnDate;
                q.IssueDate = l.IssueDate;
                q.DueDate = l.DueDate;

                db.SaveChanges();

                return Ok(new ApiResponse<Loans>
                {
                    Success = true,
                    Message = "Всё получилось",
                    Data = q
                });
           // }
          //  catch
           // {
         //       return StatusCode(505, new ApiResponse<Loans>
                //{
                //    Success = false,
                //    Message = "не круто",
                //    Data = null
                //});
           // }

        }
        [HttpDelete("{id}")]
        public IActionResult DeleteLoans(int id)
        {
            try
            {
                var q = db.Loanss.FirstOrDefault(s=> s.LoansId == id);
                if(q == null)
                {
                    return StatusCode(505, new ApiResponse<Loans>
                    {
                        Success = true,
                        Message = "не получилось",
                        Data = null
                    });
                }
                db.Loanss.Remove(q);
                db.SaveChanges();
                return Ok(new ApiResponse<Loans>
                {
                    Success = true,
                    Message = "Обьект успешно удалён",
                    Data = q
                });
            }
            catch
            {
                return StatusCode(505, new ApiResponse<Loans>
                {
                    Success = false,
                    Message = "Скорей всего неправильно ввёл данные",
                    Data = null
                });
            }
        }
        [HttpGet("Books")]
        public IActionResult GetBooks()
        {

            var l = db.Bookss.ToList();
            return Ok(new ApiResponse<List<Books>> { Success = true, Message = "Ну вроде окей",  Data = l});
        }
    }
}
