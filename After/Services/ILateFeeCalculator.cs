using System.Threading.Tasks;
using After.Models;

namespace After.Services
{
    public interface ILateFeeCalculator
    {
        Task<int> Calculate(Member member, BookCategory bookCategory);
    }
}

