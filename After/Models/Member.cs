using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using After.Services;

namespace After.Models
{
    public class Member : Entity
    {
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public string Email { get; private set; }

        public int NumberOfActiveLoans { get; set; }
        public IEnumerable<Loan> ActiveLoans => _activeLoans;
        private readonly List<Loan> _activeLoans = [];


        public async Task<Loan> CheckOutBook(BookCategory bookCategory, ILateFeeCalculator lateFeeCalculator)
        {
            var lateFee = await lateFeeCalculator.Calculate(this, bookCategory);

            var loan = new Loan(this, bookCategory, lateFee);

            _activeLoans.Add(loan);
            NumberOfActiveLoans++;

            return loan;
        }

        public void ReturnBook(Guid loanId)
        {
            var loan = ActiveLoans.SingleOrDefault(l => l.Id == loanId) ?? throw new ArgumentException("Loan not found.", nameof(loanId));

            loan.Return();
            NumberOfActiveLoans--;
        }
    }
}