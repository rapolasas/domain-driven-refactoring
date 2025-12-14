using System.Threading.Tasks;
using After.Model;

namespace After.Services
{
    public interface ILateFeeCalculator
    {
        Task<int> Calculate(Member member, BookCategory bookCategory);
    }
}

