using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Before.Services;

namespace Before.Models;

public class Member : Entity
{
    private List<Loan> _activeLoans = new List<Loan>();
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }

    public IReadOnlyList<Loan> ActiveLoans
    {
        get => _activeLoans;
        private set => _activeLoans = value.ToList();
    }

    public int NumberOfActiveLoans { get; private set; }

    public async Task<Loan> CheckoutBook(
        BookCategory bookCategory,
        ILateFeeCalculator lateFeeCalculator,
        CancellationToken cancellationToken)
    {
        var lateFee = await lateFeeCalculator.CalculateLateFee(this, bookCategory, cancellationToken);
        
        var loan = new Loan
        {
            Member = this,
            Category = bookCategory,
            LateFee = lateFee,
            DueDate = bookCategory.CalculateDueDate()
        };
            
        _activeLoans.Add(loan);
        NumberOfActiveLoans++;
        return loan;
    }

    public void ReturnBook(Guid loanId)
    {
        var loan = ActiveLoans.SingleOrDefault(l => l.Id == loanId)
                   ?? throw new ArgumentException("Loan not found.", nameof(loanId));

        loan.DueDate = DateTime.Today;
        NumberOfActiveLoans--;
    }
}