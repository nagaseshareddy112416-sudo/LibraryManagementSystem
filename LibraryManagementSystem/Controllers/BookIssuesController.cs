using LibraryManagementSystem.DTOs;
using LibraryManagementSystem.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookIssuesController : ControllerBase
    {
        private readonly IBookIssueService _bookIssueService;

        public BookIssuesController(IBookIssueService bookIssueService)
        {
            _bookIssueService = bookIssueService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _bookIssueService.GetAllAsync();
            return Ok(data);
        }

        [HttpPost("issue")]
        public async Task<IActionResult> IssueBook([FromBody] IssueBookDto dto)
        {
            var result = await _bookIssueService.IssueBookAsync(dto);

            if (result == "Book not found")
                return NotFound(result);

            if (result == "Student not found")
                return NotFound(result);

            if (result == "Book is out of stock")
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("return")]
        public async Task<IActionResult> ReturnBook([FromBody] ReturnBookDto dto)
        {
            var result = await _bookIssueService.ReturnBookAsync(dto);

            if (result == "Issue record not found")
                return NotFound(result);

            if (result == "Book already returned")
                return BadRequest(result);

            return Ok(result);
        }
    }
}