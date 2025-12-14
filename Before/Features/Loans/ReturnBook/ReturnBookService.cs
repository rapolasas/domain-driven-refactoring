using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Before.Data;
using Microsoft.EntityFrameworkCore;

namespace Before.Features.Loans.ReturnBook
{
    public class ReturnBookService
    {
        private readonly AppDbContext _appDbContext;

        public ReturnBookService(AppDbContext appDbContext) => _appDbContext = appDbContext;

        public async Task Return(ReturnBookRequest request, CancellationToken cancellationToken)
        {
            var member = await _appDbContext.Members
                .Include(m => m.ActiveLoans)
                .SingleOrDefaultAsync(m => m.Id == request.MemberId, cancellationToken);

            var loan = member.ActiveLoans.SingleOrDefault(l => l.Id == request.LoanId)
                ?? throw new ArgumentException("Loan not found.", nameof(request.LoanId));

            loan.DueDate = DateTime.Today;
            member.NumberOfActiveLoans--;

            await _appDbContext.SaveChangesAsync(cancellationToken);
        }
    }
}

