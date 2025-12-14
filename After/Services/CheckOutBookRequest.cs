using System;
using MediatR;

namespace After.Services
{
    public class CheckOutBookRequest : IRequest
    {
        public Guid MemberId { get; set; }
        public Guid BookCategoryId { get; set; }
    }
}

