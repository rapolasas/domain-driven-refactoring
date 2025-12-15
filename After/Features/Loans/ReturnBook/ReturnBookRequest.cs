using System;
using MediatR;

namespace After.Features.Loans.ReturnBook;

public class ReturnBookRequest : IRequest
{
    public Guid LoanId { get; set; }
    public Guid MemberId { get; set; }
}