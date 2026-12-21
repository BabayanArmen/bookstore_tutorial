using BookStore.DTOs.Publisher;
using BookStore.Filters;
using BookStore.Services.PublisherServices;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers
{
    [Route("api/publisher")]
    [ApiController]
    public class PublisherController(IPublisherService _publisherService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery]PublisherFilter filter)
        {
            var result = await _publisherService.GetAll(filter);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _publisherService.GetById(id);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] CreatePublisherDto dto)
        {
            var result = await _publisherService.Add(dto);
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdatePublisherDto dto)
        {
            var result = await _publisherService.Update(dto);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _publisherService.Delete(id);
            return Ok(result);
        }

        [HttpPost("{publisherId}/authors")]
        public async Task<IActionResult> AddAuthors([FromBody] AddAuthorsToPublisherDto dto, [FromRoute] int publisherId)
        {
            var result = await _publisherService.AddAuthors(dto.AuthorIds, publisherId);
            return Ok(result);
        }

        [HttpDelete("{publisherId}/authors")]
        public async Task<IActionResult> RemoveAuthors([FromBody] RemoveAuthorsFromPublisherDto dto, [FromRoute] int publisherId)
        {
            var result = await _publisherService.RemoveAuthors(dto.AuthorIds, publisherId);
            return Ok(result);
        }

    }
}
