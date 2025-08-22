using BareskrimApp.Models;

namespace BareskrimApp.Services;

public interface IWorkflowService
{
	Task<bool> SendLaporanAsync(int laporanId);
	Task<bool> AssignCaseToInvestigatorAsync(int kasusId, string penyidik);
	Task<bool> CompleteInvestigationAsync(int kasusId);
	Task<bool> ApproveCaseAsync(int kasusId);
	Task<bool> RejectCaseAsync(int kasusId);
	Task<bool> CloseCaseAsync(int kasusId);
}


