using System;

namespace After.Models
{
    public class Loan : Entity
    {
        public Member Member { get; private set; }
        public BookCategory Category { get; private set; }
        public DateTime DueDate { get; private set; }
        public int LateFee { get; private set; }

        private Loan() { }

        public Loan(
            Member member, 
            BookCategory category, 
            int lateFee)
        {
            Member = member;
            Category = category;
            DueDate = category.CalculateDueDate();
            LateFee = lateFee;
        }

        public void Return()
        {
            DueDate = DateTime.Now;
        }
    }
}

