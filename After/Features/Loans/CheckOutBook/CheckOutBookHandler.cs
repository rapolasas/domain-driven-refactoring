using System.Threading;
using System.Threading.Tasks;
using MediatR;

namespace After.Services
{
    public class CheckOutBookHandler : IRequestHandler<CheckOutBookRequest>
    {
        private readonly AppDbContext _appDbContext;
        private readonly ILateFeeCalculator _lateFeeCalculator;

        public CheckOutBookHandler(
            AppDbContext appDbContext, ILateFeeCalculator lateFeeCalculator)
        {
            _appDbContext = appDbContext;
            _lateFeeCalculator = lateFeeCalculator;
        }

        public async Task Handle(CheckOutBookRequest request, CancellationToken cancellationToken)
        {
            var member = await _appDbContext.Members.FindAsync(request.MemberId, cancellationToken);

            var bookCategory = await _appDbContext.BookCategories.FindAsync(request.BookCategoryId, cancellationToken);

            var loan = await member.CheckOutBook(bookCategory, _lateFeeCalculator);

            await _appDbContext.Loans.AddAsync(loan, cancellationToken);

            await _appDbContext.SaveChangesAsync(cancellationToken);
        }
    }

}

