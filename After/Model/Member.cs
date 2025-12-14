using System.Collections.Generic;
using System.Threading.Tasks;
using After.Services;

namespace After.Model
{
    public class Member : Entity
    {
        private readonly List<Loan> _activeLoans = new List<Loan>();

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }

        public IEnumerable<Loan> ActiveLoans => _activeLoans;

        public int NumberOfActiveLoans { get; set; }

        public async Task<Loan> CheckOutBook(BookCategory bookCategory, ILateFeeCalculator lateFeeCalculator)
        {
            var lateFee = await lateFeeCalculator.Calculate(this, bookCategory);

            var loan = new Loan(this, bookCategory, lateFee);

            _activeLoans.Add(loan);

            NumberOfActiveLoans++;

            return loan;
        }
    }
}