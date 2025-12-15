using System;
using Ardalis.SmartEnum;

namespace After.Models
{
    public abstract class DueDateCalculation : SmartEnum<DueDateCalculation>
    {
        public static readonly DueDateCalculation FromCheckoutDate = new FromCheckoutDateType();
        public static readonly DueDateCalculation FixedDate = new FixedDateType();

        protected DueDateCalculation(string name, int value) : base(name, value)
        {
        }

        private class FromCheckoutDateType : DueDateCalculation
        {
            public FromCheckoutDateType() : base(nameof(FromCheckoutDate), 1)
            {
            }

            public override DateTime CalculateDueDate(BookCategory bookCategory) 
                => DateTime.Today.AddDays(bookCategory.DaysAllowed);
        }

        private class FixedDateType : DueDateCalculation
        {
            public FixedDateType() : base(nameof(FixedDate), 2)
            {
            }

            public override DateTime CalculateDueDate(BookCategory bookCategory) =>
                bookCategory.FixedDueDate?.AddDays(bookCategory.DaysAllowed) ?? throw new InvalidOperationException();
        }

        public abstract DateTime CalculateDueDate(BookCategory bookCategory);
    }
}

