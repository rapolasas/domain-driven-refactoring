using System;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Before.Data;
using Before.Models;
using Microsoft.EntityFrameworkCore;

namespace Before.Services;

public class BookService
{
    private readonly AppDbContext _appDbContext;
    private readonly ILateFeeCalculator _lateFeeCalculator;

    public BookService(
        AppDbContext appDbContext,
        ILateFeeCalculator lateFeeCalculator)
    {
        _appDbContext = appDbContext;
        _lateFeeCalculator = lateFeeCalculator;
    }

    public async Task CheckOut(Guid memberId, Guid bookCategoryId, CancellationToken cancellationToken)
    {
        var member = await _appDbContext.Members.FindAsync([memberId], cancellationToken);
        var bookCategory = await _appDbContext.BookCategories.FindAsync([bookCategoryId], cancellationToken);

        var loan = await member.CheckoutBook(bookCategory, _lateFeeCalculator, cancellationToken);

        _appDbContext.Loans.Add(loan);
        await _appDbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task Return(Guid loanId, Guid memberId, CancellationToken cancellationToken)
    {
        var member = await _appDbContext.Members
            .Include(m => m.ActiveLoans)
            .SingleOrDefaultAsync(m => m.Id == memberId, cancellationToken);

        member.ReturnBook(loanId);

        await _appDbContext.SaveChangesAsync(cancellationToken);
    }
}