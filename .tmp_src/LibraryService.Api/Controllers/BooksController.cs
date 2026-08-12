using LibraryService.Domain.Entities;
using LibraryService.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryService.Api.Controllers
{
    [ApiController]
    [Route("api/libraries/{libraryId}/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly ILibrariesService _librariesService;
        private readonly IBooksService _booksService;

        public BooksController(IBooksService booksService, ILibrariesService librariesService)
        {
            _librariesService = librariesService;
            _booksService = booksService;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll(int libraryId)
        {
            var books = await _booksService.Get(libraryId, null);
            return Ok(books);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Add(int libraryId, [FromBody] Book book)
        {
            book.LibraryId = libraryId;
            var created = await _booksService.Add(book);
            return Ok(created);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int libraryId, int id, [FromBody] Book book)
        {
            book.Id = id;
            book.LibraryId = libraryId;
            var updated = await _booksService.Update(book);
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int libraryId, int id)
        {
            var books = await _booksService.Get(libraryId, new[] { id });
            var book = books.FirstOrDefault();
            if (book == null)
                return NotFound();

            await _booksService.Delete(book);
            return NoContent();
        }
    }
}
