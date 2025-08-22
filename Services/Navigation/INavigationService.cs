namespace BareskrimApp.Services;

public interface INavigationService
{
	string GetBackUrl(string currentPath);
	string GetReportDetailUrl(int reportId);
	string GetCaseDetailUrl(int caseId);
	string GetUploadDocumentUrl(int? caseId);
	string GetReportsListUrl();
	string GetCasesListUrl();
	string GetApprovalsUrl();
}


