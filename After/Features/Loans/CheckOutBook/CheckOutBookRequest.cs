using System;
using MediatR;

namespace After.Features.Loans.CheckOutBook
{
    public class CheckOutBookRequest : IRequest
    {
        public Guid MemberId { get; set; }
        public Guid BookCategoryId { get; set; }
    }
}

