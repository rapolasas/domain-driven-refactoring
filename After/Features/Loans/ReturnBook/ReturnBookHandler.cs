using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using After.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace After.Features.Loans.ReturnBook;

public class ReturnBookHandler : IRequestHandler<ReturnBookRequest>
{
    private readonly AppDbContext _appDbContext;
    
    public ReturnBookHandler(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }
    
    public async Task Handle(ReturnBookRequest request, CancellationToken cancellationToken)
    {
        var member = await _appDbContext.Members
            .Include(m => m.ActiveLoans)
            .SingleAsync(m => m.Id == request.MemberId, cancellationToken);
        
        member.ReturnBook(request.LoanId);

        await _appDbContext.SaveChangesAsync(cancellationToken);
    }
}