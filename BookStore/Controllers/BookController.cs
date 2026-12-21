using BookStore.DTOs.Book;
using BookStore.Filters;
using BookStore.Services.BookServices;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers
{
    [ApiController]
    [Route("api/book")]
    public class BookController(IBookService _bookService) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] BookFilter filter)
        {
            var result = await _bookService.GetAll(filter);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _bookService.GetById(id);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] CreateBookDto dto)
        {
            var result = await _bookService.Add(dto);
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateBookDto dto)
        {
            var result = await _bookService.Update(dto);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _bookService.Delete(id);
            return Ok(result);
        }
    }
}
