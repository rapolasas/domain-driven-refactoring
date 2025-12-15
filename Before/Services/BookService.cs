using System;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Before.Data;
using Before.Models;
using Microsoft.EntityFrameworkCore;

namespace Before.Services
{
    public class BookService
    {
        private readonly AppDbContext _appDbContext;
        private readonly HttpClient _httpClient;

        public BookService(
            AppDbContext appDbContext,
            HttpClient httpClient)
        {
            _appDbContext = appDbContext;
            _httpClient = httpClient;
        }

        public async Task CheckOut(Guid memberId, Guid bookCategoryId, CancellationToken cancellationToken)
        {
            var member = await _appDbContext.Members.FindAsync([memberId], cancellationToken);
            var bookCategory = await _appDbContext.BookCategories.FindAsync([bookCategoryId], cancellationToken);

            // Calculate late fee
            var response = await _httpClient.GetAsync(
                $"/calculate-late-fee?email={member.Email}&bookCategory={bookCategory.Name}",
                cancellationToken);

            response.EnsureSuccessStatusCode();

            await using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
            var lateFee = await JsonSerializer.DeserializeAsync<int>(responseStream, cancellationToken: cancellationToken);

            // Calculate due date
            DateTime dueDate;

            switch (bookCategory.DueDateCalculation)
            {
                case DueDateCalculation.FromCheckoutDate:
                    dueDate = DateTime.Today.AddDays(bookCategory.DaysAllowed);
                    break;
                case DueDateCalculation.FixedDate:
                    dueDate = bookCategory.FixedDueDate?.AddDays(bookCategory.DaysAllowed)
                                   ?? throw new InvalidOperationException();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            // Check out book
            var loan = new Loan
            {
                Member = member,
                Category = bookCategory,
                LateFee = lateFee,
                DueDate = dueDate
            };
            
            member.ActiveLoans.Add(loan);
            member.NumberOfActiveLoans++;

            _appDbContext.Loans.Add(loan);
            await _appDbContext.SaveChangesAsync(cancellationToken);
        }
        
        public async Task Return(Guid loanId, Guid memberId, CancellationToken cancellationToken)
        {
            var member = await _appDbContext.Members
                .Include(m => m.ActiveLoans)
                .SingleOrDefaultAsync(m => m.Id == memberId, cancellationToken);

            var loan = member.ActiveLoans.SingleOrDefault(l => l.Id == loanId)
                       ?? throw new ArgumentException("Loan not found.", nameof(loanId));

            loan.DueDate = DateTime.Today;
            member.NumberOfActiveLoans--;

            await _appDbContext.SaveChangesAsync(cancellationToken);
        }
    }
}

