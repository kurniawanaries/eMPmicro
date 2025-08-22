using BareskrimApp.Models;

namespace BareskrimApp.Services;

public interface IDokumenService
{
	Task<List<Dokumen>> GetAllDokumenAsync();
	Task<Dokumen?> GetDokumenByIdAsync(int id);
	Task<List<Dokumen>> GetDokumenByKasusIdAsync(int kasusId);
	Task<Dokumen> CreateDokumenAsync(Dokumen dokumen);
	Task<bool> DeleteDokumenAsync(int id);
	Task<long> GetTotalDokumenSizeAsync();
}


