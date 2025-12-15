using System;

namespace Before.Models;

public class BookCategory : Entity
{
	public string Name { get; set; }
	public DueDateCalculation DueDateCalculation { get; set; }
	public int DaysAllowed { get; set; }
	public DateTime? FixedDueDate { get; set; }

	public DateTime CalculateDueDate()
	{
		DateTime dueDate;

		switch (DueDateCalculation)
		{
			case DueDateCalculation.FromCheckoutDate:
				dueDate = DateTime.Today.AddDays(DaysAllowed);
				break;
			case DueDateCalculation.FixedDate:
				dueDate = FixedDueDate?.AddDays(DaysAllowed)
				          ?? throw new InvalidOperationException();
				break;
			default:
				throw new ArgumentOutOfRangeException();
		}

		return dueDate;
	}
}