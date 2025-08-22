using BareskrimApp.Models;

namespace BareskrimApp.Services;

public interface ILaporanService
{
	Task<List<Laporan>> GetAllLaporanAsync();
	Task<Laporan?> GetLaporanByIdAsync(int id);
	Task<Laporan> CreateLaporanAsync(Laporan laporan);
	Task UpdateLaporanStatusAsync(int laporanId, StatusLaporan newStatus);
	Task<List<Laporan>> GetLaporanByStatusAsync(StatusLaporan status);
	Task<List<Laporan>> SearchLaporanAsync(string searchTerm);
	Task<bool> DeleteLaporanAsync(int id);
	Task<List<Laporan>> GetFilteredLaporanAsync(StatusLaporan? status, string? searchTerm);
}


