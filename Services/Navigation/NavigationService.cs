namespace BareskrimApp.Services;

public class NavigationService : INavigationService
{
	public string GetBackUrl(string currentPath)
	{
		if (currentPath.Contains("/supervisor/", StringComparison.OrdinalIgnoreCase))
			return "/supervisor/approvals";
		else if (currentPath.Contains("/investigator/", StringComparison.OrdinalIgnoreCase))
			return "/investigator/cases";
		else if (currentPath.Contains("/officer/", StringComparison.OrdinalIgnoreCase))
			return "/officer/reports";
		
		return "/";
	}

	public string GetReportDetailUrl(int reportId)
	{
		return $"/officer/report/{reportId}";
	}

	public string GetCaseDetailUrl(int caseId)
	{
		return $"/investigator/case/{caseId}";
	}

	public string GetUploadDocumentUrl(int? caseId)
	{
		return caseId.HasValue ? $"/investigator/upload?kasusId={caseId.Value}" : "/investigator/upload";
	}

	public string GetReportsListUrl()
	{
		return "/officer/reports";
	}

	public string GetCasesListUrl()
	{
		return "/investigator/cases";
	}

	public string GetApprovalsUrl()
	{
		return "/supervisor/approvals";
	}
}


