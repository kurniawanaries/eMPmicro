using BareskrimApp.Models;

namespace BareskrimApp.Services;

public interface IKasusService
{
	Task<List<Kasus>> GetAllKasusAsync();
	Task<Kasus?> GetKasusByIdAsync(int id);
	Task<Kasus> CreateKasusAsync(Kasus kasus);
	Task UpdateKasusStatusAsync(int kasusId, StatusKasus newStatus);
	Task UpdateKasusPenyidikAsync(int kasusId, string penyidik, string catatan);
	Task<List<Kasus>> GetKasusByStatusAsync(StatusKasus status);
	Task<List<Kasus>> GetKasusByInvestigatorAsync(string investigator);
	Task<List<string>> GetAllPenyidikAsync();
	Task<List<Kasus>> GetFilteredKasusAsync(StatusKasus? status, string? searchTerm, string? investigator);
	Task<List<Kasus>> GetApprovalPendingKasusAsync();
	Task<List<Kasus>> GetActiveInvestigationKasusAsync();
}


