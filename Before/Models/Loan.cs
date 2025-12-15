using System;

namespace Before.Models
{
    public class Loan : Entity
    {
        public Member Member { get; set; }
        public BookCategory Category { get; set; }
        public DateTime DueDate { get; set; }
        public int LateFee { get; set; }
    }
}

