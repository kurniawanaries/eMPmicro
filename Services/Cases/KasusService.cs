using BareskrimApp.Data;
using BareskrimApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BareskrimApp.Services;

public class KasusService : IKasusService
{
	private readonly BareskrimDbContext _context;

	public KasusService(BareskrimDbContext context)
	{
		_context = context;
	}

	public async Task<List<Kasus>> GetAllKasusAsync()
	{
		return await _context.Kasus
			.Include(k => k.Laporan)
			.Include(k => k.Dokumen)
			.OrderByDescending(k => k.TanggalDibuat)
			.ToListAsync();
	}

	public async Task<Kasus?> GetKasusByIdAsync(int id)
	{
		return await _context.Kasus
			.Include(k => k.Laporan)
			.Include(k => k.Dokumen)
			.FirstOrDefaultAsync(k => k.Id == id);
	}

	public async Task<Kasus> CreateKasusAsync(Kasus kasus)
	{
		_context.Kasus.Add(kasus);
		await _context.SaveChangesAsync();
		return kasus;
	}

	public async Task UpdateKasusStatusAsync(int kasusId, StatusKasus newStatus)
	{
		var kasus = await _context.Kasus.FindAsync(kasusId);
		if (kasus != null)
		{
			kasus.Status = newStatus;
			if (newStatus == StatusKasus.MenungguPersetujuan)
			{
				kasus.TanggalSelesai = DateTime.Now;
			}
			await _context.SaveChangesAsync();
		}
	}

	public async Task UpdateKasusPenyidikAsync(int kasusId, string penyidik, string catatan)
	{
		var kasus = await _context.Kasus.FindAsync(kasusId);
		if (kasus != null)
		{
			kasus.Penyidik = penyidik;
			kasus.CatatanPenyidik = catatan;
			kasus.Status = StatusKasus.DalamPenyelidikan;
			await _context.SaveChangesAsync();
		}
	}

	public async Task<List<Kasus>> GetKasusByStatusAsync(StatusKasus status)
	{
		return await _context.Kasus
			.Include(k => k.Laporan)
			.Include(k => k.Dokumen)
			.Where(k => k.Status == status)
			.OrderByDescending(k => k.TanggalDibuat)
			.ToListAsync();
	}

	public async Task<List<Kasus>> GetKasusByPenyidikAsync(string penyidik)
	{
		return await _context.Kasus
			.Include(k => k.Laporan)
			.Include(k => k.Dokumen)
			.Where(k => k.Penyidik == penyidik)
			.OrderByDescending(k => k.TanggalDibuat)
			.ToListAsync();
	}

	public async Task<List<Kasus>> GetKasusByInvestigatorAsync(string investigator)
	{
		return await _context.Kasus
			.Include(k => k.Laporan)
			.Include(k => k.Dokumen)
			.Where(k => k.Penyidik == investigator)
			.OrderByDescending(k => k.TanggalDibuat)
			.ToListAsync();
	}

	public async Task<List<string>> GetAllPenyidikAsync()
	{
		return await _context.Kasus
			.Where(k => !string.IsNullOrEmpty(k.Penyidik))
			.Select(k => k.Penyidik)
			.Distinct()
			.OrderBy(x => x)
			.ToListAsync();
	}

	public async Task<List<Kasus>> GetFilteredKasusAsync(StatusKasus? status, string? searchTerm, string? investigator)
	{
		var query = _context.Kasus.AsQueryable();

		if (status.HasValue)
		{
			query = query.Where(k => k.Status == status.Value);
		}

		if (!string.IsNullOrWhiteSpace(investigator))
		{
			query = query.Where(k => k.Penyidik == investigator);
		}

		if (!string.IsNullOrWhiteSpace(searchTerm))
		{
			query = query.Where(k => 
				k.NomorKasus.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
		}

		return await query
			.Include(k => k.Laporan)
			.Include(k => k.Dokumen)
			.OrderByDescending(k => k.TanggalDibuat)
			.ToListAsync();
	}

	public async Task<List<Kasus>> GetApprovalPendingKasusAsync()
	{
		return await _context.Kasus
			.Include(k => k.Laporan)
			.Where(k => k.Status == StatusKasus.MenungguPersetujuan || 
					   k.Status == StatusKasus.Disetujui || 
					   k.Status == StatusKasus.Ditolak || 
					   k.Status == StatusKasus.Ditutup)
			.OrderByDescending(k => k.TanggalDibuat)
			.ToListAsync();
	}

	public async Task<List<Kasus>> GetActiveInvestigationKasusAsync()
	{
		return await _context.Kasus
			.Include(k => k.Laporan)
			.Where(k => k.Status == StatusKasus.DalamPenyelidikan || k.Status == StatusKasus.Baru)
			.OrderByDescending(k => k.TanggalDibuat)
			.ToListAsync();
	}

	public async Task<bool> DeleteKasusAsync(int id)
	{
		var kasus = await _context.Kasus.FindAsync(id);
		if (kasus != null)
		{
			_context.Kasus.Remove(kasus);
			await _context.SaveChangesAsync();
			return true;
		}
		return false;
	}
}


