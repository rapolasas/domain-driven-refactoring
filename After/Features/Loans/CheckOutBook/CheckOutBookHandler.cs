using System.Threading;
using System.Threading.Tasks;
using After.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace After.Features.Loans.CheckOutBook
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
            var member = await _appDbContext.Members.SingleAsync(e => e.Id == request.MemberId, cancellationToken);
            var bookCategory = await _appDbContext.BookCategories.SingleAsync(e => e.Id == request.BookCategoryId, cancellationToken);

            var loan = await member.CheckOutBook(bookCategory, _lateFeeCalculator);

            _appDbContext.Loans.Add(loan);
            await _appDbContext.SaveChangesAsync(cancellationToken);
        }
    }

}

