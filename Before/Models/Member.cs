using System.Collections.Generic;

namespace Before.Models
{
    public class Member : Entity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public List<Loan> ActiveLoans { get; set; } = new List<Loan>();
        public int NumberOfActiveLoans { get; set; }
    }
}