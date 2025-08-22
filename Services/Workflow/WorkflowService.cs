using BareskrimApp.Models;

namespace BareskrimApp.Services;

public class WorkflowService : IWorkflowService
{
	private readonly ILaporanService _laporanService;
	private readonly IKasusService _kasusService;

	public WorkflowService(ILaporanService laporanService, IKasusService kasusService)
	{
		_laporanService = laporanService;
		_kasusService = kasusService;
	}

	public async Task<bool> SendLaporanAsync(int laporanId)
	{
		try
		{
			await _laporanService.UpdateLaporanStatusAsync(laporanId, StatusLaporan.Dikirim);

			var laporan = await _laporanService.GetLaporanByIdAsync(laporanId);
			if (laporan != null)
			{
				var kasus = new Kasus
				{
					NomorKasus = $"KAS-{DateTime.Now.Year}-{laporanId:D4}",
					Status = StatusKasus.Baru,
					Penyidik = "Menunggu Penugasan",
					TanggalDibuat = DateTime.Now,
					LaporanId = laporanId
				};

				await _kasusService.CreateKasusAsync(kasus);
				return true;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public async Task<bool> AssignCaseToInvestigatorAsync(int kasusId, string penyidik)
	{
		try
		{
			var kasus = await _kasusService.GetKasusByIdAsync(kasusId);
			if (kasus != null && kasus.Status == StatusKasus.Baru)
			{
				await _kasusService.UpdateKasusPenyidikAsync(kasusId, penyidik, "Kasus telah ditugaskan dan sedang dalam penyelidikan");
				await _laporanService.UpdateLaporanStatusAsync(kasus.LaporanId, StatusLaporan.DalamProses);
				return true;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public async Task<bool> CompleteInvestigationAsync(int kasusId)
	{
		try
		{
			var kasus = await _kasusService.GetKasusByIdAsync(kasusId);
			if (kasus != null && kasus.Status == StatusKasus.DalamPenyelidikan)
			{
				await _kasusService.UpdateKasusStatusAsync(kasusId, StatusKasus.MenungguPersetujuan);
				await _laporanService.UpdateLaporanStatusAsync(kasus.LaporanId, StatusLaporan.Selesai);
				return true;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public async Task<bool> ApproveCaseAsync(int kasusId)
	{
		try
		{
			var kasus = await _kasusService.GetKasusByIdAsync(kasusId);
			if (kasus != null && kasus.Status == StatusKasus.MenungguPersetujuan)
			{
				await _kasusService.UpdateKasusStatusAsync(kasusId, StatusKasus.Disetujui);
				return true;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public async Task<bool> RejectCaseAsync(int kasusId)
	{
		try
		{
			var kasus = await _kasusService.GetKasusByIdAsync(kasusId);
			if (kasus != null && kasus.Status == StatusKasus.MenungguPersetujuan)
			{
				await _kasusService.UpdateKasusStatusAsync(kasusId, StatusKasus.Ditolak);
				return true;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public async Task<bool> CloseCaseAsync(int kasusId)
	{
		try
		{
			var kasus = await _kasusService.GetKasusByIdAsync(kasusId);
			if (kasus != null)
			{
				await _kasusService.UpdateKasusStatusAsync(kasusId, StatusKasus.Ditutup);
				await _laporanService.UpdateLaporanStatusAsync(kasus.LaporanId, StatusLaporan.Ditutup);
				return true;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}
}


