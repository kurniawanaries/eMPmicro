using System.Threading.Tasks;
using BareskrimApp.Models;

namespace BareskrimApp.Services;

public class CaseDetailService : ICaseDetailService
{
	private readonly IKasusService _kasusService;

	public CaseDetailService(IKasusService kasusService)
	{
		_kasusService = kasusService;
	}

	public Task<Kasus?> GetKasusDetailAsync(int kasusId)
	{
		return _kasusService.GetKasusByIdAsync(kasusId);
	}
}


