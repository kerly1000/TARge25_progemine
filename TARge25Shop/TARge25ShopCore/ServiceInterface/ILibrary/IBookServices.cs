using TARge25Shop.Core.Domain.Library;
using TARge25Shop.Core.Dto.Library;

namespace TARge25Shop.Core.ServiceInterface.ILibrary
{
    public interface IBookServices
    {
        Task<Book> Create(BookDto dto);
        Task<List<Book>> GetBooksBy(BookDto dto);
    }
}