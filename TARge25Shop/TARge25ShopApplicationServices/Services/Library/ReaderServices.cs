using TARge25Shop.Core.Domain.Library;
using TARge25Shop.Core.Dto.Library;
using TARge25Shop.Core.ServiceInterface.ILibrary;
using TARge25Shop.Data;


namespace TARge25Shop.ApplicationServices.Services.Library
{
    public class ReaderServices : IReaderServices
    {
        private readonly TARge25ShopContext _context;

        public ReaderServices(TARge25ShopContext context)
        {
            _context = context;
        }

        public async Task<Reader> Create(ReaderDto dto)
        {
            Reader reader = new Reader();

            reader.Id = Guid.NewGuid();
            reader.FullName = dto.FullName;
            reader.Email = dto.Email;

            await _context.Readers.AddAsync(reader);
            await _context.SaveChangesAsync();

            return reader;
        }
    }
}