using System;

namespace After.Model
{
    public class Loan : Entity
    {
        public Member Member { get; private set; }
        public BookCategory Category { get; private set; }
        public DateTime DueDate { get; private set; }
        public int LateFee { get; private set; }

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

        private Loan()
        {
        }
    }
}

