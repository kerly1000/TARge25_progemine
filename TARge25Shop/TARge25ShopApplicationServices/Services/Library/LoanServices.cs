using TARge25Shop.Core.Domain.Library;
using TARge25Shop.Core.Dto.Library;
using TARge25Shop.Core.ServiceInterface.ILibrary;

using TARge25Shop.Data;

namespace TARge25Shop.ApplicationServices.Services.Library
{
    public class LoanServices : ILoanServices

    {
        private readonly TARge25ShopContext _context;

        public LoanServices(TARge25ShopContext context)
        {
            _context = context;
        }

        public async Task<Loan> Create(LoanDto dto)
        {
            Loan loan = new Loan();

            loan.Id = Guid.NewGuid();
            loan.BookId = dto.BookId;
            loan.ReaderId = dto.ReaderId;
            loan.LoanDate = DateTime.Now;

            await _context.Loans.AddAsync(loan);
            await _context.SaveChangesAsync();

            return loan;
        }
    }
}