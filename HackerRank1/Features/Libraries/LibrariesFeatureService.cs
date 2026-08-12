using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryService.Application.Interfaces;
using LibraryService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using LibraryContext = LibraryService.WebAPI.Data.LibraryContext;

namespace LibraryService.Features.Libraries
{
    public class LibrariesFeatureService : ILibrariesService
    {
        private readonly LibraryContext _libraryContext;

        public LibrariesFeatureService(LibraryContext libraryContext)
        {
            _libraryContext = libraryContext;
        }

        public async Task<IEnumerable<Library>> Get(int[]? ids)
        {
            var query = _libraryContext.Libraries.AsQueryable();
            if (ids != null && ids.Any())
                query = query.Where(x => ids.Contains(x.Id));

            return await query.ToListAsync();
        }

        public async Task<Library> Add(Library library)
        {
            await _libraryContext.Libraries.AddAsync(library);
            await _libraryContext.SaveChangesAsync();
            return library;
        }

        public async Task<Library> Update(Library library)
        {
            var existing = await _libraryContext.Libraries.SingleAsync(x => x.Id == library.Id);
            existing.Name = library.Name;
            existing.Location = library.Location;
            _libraryContext.Libraries.Update(existing);
            await _libraryContext.SaveChangesAsync();
            return library;
        }

        public async Task<bool> Delete(Library library)
        {
            _libraryContext.Libraries.Remove(library);
            var result = await _libraryContext.SaveChangesAsync();
            return result > 0;
        }
    }
}
