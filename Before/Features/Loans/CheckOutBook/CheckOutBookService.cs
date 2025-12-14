using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Before.Model;
using Before.Data;

namespace Before.Features.Loans.CheckOutBook
{
    public class CheckOutBookService
    {
        private readonly AppDbContext _appDbContext;
        private readonly HttpClient _httpClient;

        public CheckOutBookService(
            AppDbContext appDbContext,
            HttpClient httpClient)
        {
            _appDbContext = appDbContext;
            _httpClient = httpClient;
        }

        public async Task CheckOut(CheckOutBookRequest request, CancellationToken cancellationToken)
        {
            var member = await _appDbContext.Members.FindAsync([request.MemberId], cancellationToken);
            var bookCategory = await _appDbContext.BookCategories.FindAsync([request.BookCategoryId], cancellationToken);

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

            await _appDbContext.Loans.AddAsync(loan, cancellationToken);

            await _appDbContext.SaveChangesAsync(cancellationToken);
        }
    }
}

