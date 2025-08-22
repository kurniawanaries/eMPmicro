namespace BareskrimApp.Services;

public interface IComponentStateService
{
	Task<List<T>> GetFilteredDataAsync<T>(List<T> allData, object? statusFilter, string? searchTerm, string? investigatorFilter, Func<T, bool>? customFilter = null) where T : class;
	List<string> ExtractUniqueInvestigators<T>(List<T> data, Func<T, string> investigatorSelector) where T : class;
	Task<bool> RefreshDataAfterAction(Func<Task<bool>> action, Func<Task> refreshCallback);
}


