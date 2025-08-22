using BareskrimApp.Models;

namespace BareskrimApp.Services;

public interface IUIUtilityService
{
	string GetLaporanStatusBadgeClass(StatusLaporan status);
	string GetKasusStatusBadgeClass(StatusKasus status);
	string GetFileTypeBadgeClass(string fileType);
	string FormatFileSize(long bytes);
	string FormatDateTime(DateTime dateTime);
	string GetNavigationUrl(string currentPath, string targetPath);
}


