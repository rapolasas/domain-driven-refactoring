using System;

namespace Before.Models
{
	public class BookCategory : Entity
	{
		public string Name { get; set; }
		public DueDateCalculation DueDateCalculation { get; set; }
		public int DaysAllowed { get; set; }
		public DateTime? FixedDueDate { get; set; }
	}
}

