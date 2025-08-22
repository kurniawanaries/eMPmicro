using BareskrimApp.Data;
using BareskrimApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BareskrimApp.Services;

public class LaporanService : ILaporanService
{
	private readonly BareskrimDbContext _context;

	public LaporanService(BareskrimDbContext context)
	{
		_context = context;
	}

	public async Task<List<Laporan>> GetAllLaporanAsync()
	{
		return await _context.Laporan
			.Include(l => l.Kasus)
			.OrderByDescending(l => l.TanggalDibuat)
			.ToListAsync();
	}

	public async Task<Laporan?> GetLaporanByIdAsync(int id)
	{
		return await _context.Laporan
			.Include(l => l.Kasus)
			.FirstOrDefaultAsync(l => l.Id == id);
	}

	public async Task<Laporan> CreateLaporanAsync(Laporan laporan)
	{
		_context.Laporan.Add(laporan);
		await _context.SaveChangesAsync();
		return laporan;
	}

	public async Task UpdateLaporanStatusAsync(int laporanId, StatusLaporan newStatus)
	{
		var laporan = await _context.Laporan.FindAsync(laporanId);
		if (laporan != null)
		{
			laporan.Status = newStatus;
			await _context.SaveChangesAsync();
		}
	}

	public async Task<List<Laporan>> GetLaporanByStatusAsync(StatusLaporan status)
	{
		return await _context.Laporan
			.Include(l => l.Kasus)
			.Where(l => l.Status == status)
			.OrderByDescending(l => l.TanggalDibuat)
			.ToListAsync();
	}

	public async Task<List<Laporan>> SearchLaporanAsync(string searchTerm)
	{
		if (string.IsNullOrWhiteSpace(searchTerm))
			return await GetAllLaporanAsync();

		return await _context.Laporan
			.Include(l => l.Kasus)
			.Where(l => l.Judul.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
			           l.Deskripsi.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
			.OrderByDescending(l => l.TanggalDibuat)
			.ToListAsync();
	}

	public async Task<bool> DeleteLaporanAsync(int id)
	{
		var laporan = await _context.Laporan.FindAsync(id);
		if (laporan != null)
		{
			_context.Laporan.Remove(laporan);
			await _context.SaveChangesAsync();
			return true;
		}
		return false;
	}

	public async Task<List<Laporan>> GetFilteredLaporanAsync(StatusLaporan? status, string? searchTerm)
	{
		var query = _context.Laporan.AsQueryable();

		if (status.HasValue)
		{
			query = query.Where(l => l.Status == status.Value);
		}

		if (!string.IsNullOrWhiteSpace(searchTerm))
		{
			query = query.Where(l => 
				l.Judul.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
				l.Deskripsi.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
		}

		return await query
			.Include(l => l.Kasus)
			.OrderByDescending(l => l.TanggalDibuat)
			.ToListAsync();
	}
}


