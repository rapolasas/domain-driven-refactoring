using System;
using MediatR;

namespace Before.Features.Loans.CheckOutBook
{
    public class CheckOutBookRequest : IRequest
    {
        public Guid MemberId { get; set; }
        public Guid BookCategoryId { get; set; }
    }
}

