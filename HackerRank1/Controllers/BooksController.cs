using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using LibraryService.Application.DTOs;
using LibraryService.Application.Interfaces;
using LibraryService.Domain.Entities;

namespace LibraryService.WebAPI.Controllers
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
        public async Task<IActionResult> GetAll(int libraryId)
        {
            try
            {
                var library = (await _librariesService.Get(new[] { libraryId })).FirstOrDefault();
                if (library == null)
                    return NotFound();

                var books = await _booksService.Get(libraryId, null);
                return Ok(books);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.GetType().Name + ": " + ex.Message + "\n" + ex.StackTrace);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Add(int libraryId, [FromBody] BookForm bookForm)
        {
            try
            {
                var library = (await _librariesService.Get(new[] { libraryId })).FirstOrDefault();
                if (library == null)
                    return NotFound();

                var book = new Book
                {
                    Name = bookForm?.Name ?? "",
                    Category = bookForm?.Category ?? "",
                    LibraryId = libraryId
                };
                var created = await _booksService.Add(book);
                return StatusCode(201, created);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.GetType().Name + ": " + ex.Message + "\n" + ex.StackTrace);
            }
        }
    }
}