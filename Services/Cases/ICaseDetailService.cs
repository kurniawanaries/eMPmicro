using System.Threading.Tasks;
using BareskrimApp.Models;

namespace BareskrimApp.Services;

public interface ICaseDetailService
{
	Task<Kasus?> GetKasusDetailAsync(int kasusId);
}


