using BareskrimApp.Data;
using BareskrimApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BareskrimApp.Services;

public class DokumenService : IDokumenService
{
	private readonly BareskrimDbContext _context;

	public DokumenService(BareskrimDbContext context)
	{
		_context = context;
	}

	public async Task<List<Dokumen>> GetAllDokumenAsync()
	{
		return await _context.Dokumen
			.Include(d => d.Kasus)
			.OrderByDescending(d => d.TanggalUpload)
			.ToListAsync();
	}

	public async Task<Dokumen?> GetDokumenByIdAsync(int id)
	{
		return await _context.Dokumen
			.Include(d => d.Kasus)
			.FirstOrDefaultAsync(d => d.Id == id);
	}

	public async Task<List<Dokumen>> GetDokumenByKasusIdAsync(int kasusId)
	{
		return await _context.Dokumen
			.Where(d => d.KasusId == kasusId)
			.OrderByDescending(d => d.TanggalUpload)
			.ToListAsync();
	}

	public async Task<Dokumen> CreateDokumenAsync(Dokumen dokumen)
	{
		_context.Dokumen.Add(dokumen);
		await _context.SaveChangesAsync();
		return dokumen;
	}

	public async Task<bool> DeleteDokumenAsync(int id)
	{
		var dokumen = await _context.Dokumen.FindAsync(id);
		if (dokumen != null)
		{
			_context.Dokumen.Remove(dokumen);
			await _context.SaveChangesAsync();
			return true;
		}
		return false;
	}

	public async Task<long> GetTotalDokumenSizeAsync()
	{
		return await _context.Dokumen.SumAsync(d => d.UkuranFile);
	}
}


