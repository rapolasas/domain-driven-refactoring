using System;
using MediatR;

namespace Before.Features.Loans.ReturnBook
{
    public class ReturnBookRequest : IRequest
    {
        public Guid LoanId { get; set; }
        public Guid MemberId { get; set; }
    } 
}

