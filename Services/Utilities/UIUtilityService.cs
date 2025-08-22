using BareskrimApp.Models;

namespace BareskrimApp.Services;

public class UIUtilityService : IUIUtilityService
{
	public string GetLaporanStatusBadgeClass(StatusLaporan status)
	{
		return status switch
		{
			StatusLaporan.Draft => "bg-secondary",
			StatusLaporan.Dikirim => "bg-primary",
			StatusLaporan.DalamProses => "bg-warning",
			StatusLaporan.Selesai => "bg-info",
			StatusLaporan.Ditutup => "bg-success",
			_ => "bg-secondary"
		};
	}

	public string GetKasusStatusBadgeClass(StatusKasus status)
	{
		return status switch
		{
			StatusKasus.Baru => "bg-secondary",
			StatusKasus.DalamPenyelidikan => "bg-warning",
			StatusKasus.MenungguPersetujuan => "bg-info",
			StatusKasus.Disetujui => "bg-success",
			StatusKasus.Ditolak => "bg-danger",
			StatusKasus.Ditutup => "bg-dark",
			_ => "bg-secondary"
		};
	}

	public string GetFileTypeBadgeClass(string fileType)
	{
		return fileType?.ToLower() switch
		{
			"pdf" => "bg-danger",
			"doc" or "docx" => "bg-primary",
			"jpg" or "jpeg" or "png" => "bg-success",
			"xls" or "xlsx" => "bg-warning",
			_ => "bg-secondary"
		};
	}

	public string FormatFileSize(long bytes)
	{
		if (bytes <= 0) return "0 KB";
		
		var kb = bytes / 1024.0;
		if (kb < 1024)
			return $"{kb:F1} KB";
		
		var mb = kb / 1024.0;
		return $"{mb:F1} MB";
	}

	public string FormatDateTime(DateTime dateTime)
	{
		return dateTime.ToString("dd/MM/yyyy HH:mm");
	}

	public string GetNavigationUrl(string currentPath, string targetPath)
	{
		if (currentPath.Contains("/supervisor/", StringComparison.OrdinalIgnoreCase))
			return "/supervisor/approvals";
		else if (currentPath.Contains("/investigator/", StringComparison.OrdinalIgnoreCase))
			return "/investigator/cases";
		else if (currentPath.Contains("/officer/", StringComparison.OrdinalIgnoreCase))
			return "/officer/reports";
		
		return targetPath;
	}
}


