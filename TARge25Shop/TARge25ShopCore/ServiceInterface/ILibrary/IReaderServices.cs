using TARge25Shop.Core.Domain.Library;
using TARge25Shop.Core.Dto.Library;

namespace TARge25Shop.Core.ServiceInterface.ILibrary
{
    public interface IReaderServices
    {
        Task<Reader> Create(ReaderDto dto);
    }
}