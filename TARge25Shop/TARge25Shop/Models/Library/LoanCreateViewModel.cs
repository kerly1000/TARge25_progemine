
using TARge25Shop.Core.Domain.Library;

namespace TARge25Shop.Models.Library
{
    public class LoanCreateViewModel
    {
        public Guid BookId { get; set; }
        public Guid ReaderId { get; set; }

        
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        
        public Book Book { get; set; }
        public Reader Reader { get; set; }
    }
}
