using BareskrimApp.Models;
using System.Reflection;

namespace BareskrimApp.Services;

public class ComponentStateService : IComponentStateService
{
	public Task<List<T>> GetFilteredDataAsync<T>(List<T> allData, object? statusFilter, string? searchTerm, string? investigatorFilter, Func<T, bool>? customFilter = null) where T : class
	{
		if (allData == null) return Task.FromResult(new List<T>());

		var filteredData = allData.AsEnumerable();

		if (statusFilter != null)
		{
			var statusProperty = typeof(T).GetProperties()
				.FirstOrDefault(p => p.PropertyType.IsEnum && p.Name.Contains("Status", StringComparison.OrdinalIgnoreCase));
			
			if (statusProperty != null)
			{
				filteredData = filteredData.Where(item => 
				{
					var value = statusProperty.GetValue(item);
					return value?.Equals(statusFilter) == true;
				});
			}
		}

		if (!string.IsNullOrWhiteSpace(investigatorFilter))
		{
			var investigatorProperty = typeof(T).GetProperties()
				.FirstOrDefault(p => p.Name.Contains("Penyidik", StringComparison.OrdinalIgnoreCase) || 
				                   p.Name.Contains("Investigator", StringComparison.OrdinalIgnoreCase));
			
			if (investigatorProperty != null)
			{
				filteredData = filteredData.Where(item => 
				{
					var value = investigatorProperty.GetValue(item)?.ToString();
					return value == investigatorFilter;
				});
			}
		}

		if (!string.IsNullOrWhiteSpace(searchTerm))
		{
			var searchableProperties = typeof(T).GetProperties()
				.Where(p => p.PropertyType == typeof(string) && 
				       (p.Name.Contains("Judul", StringComparison.OrdinalIgnoreCase) ||
				        p.Name.Contains("Deskripsi", StringComparison.OrdinalIgnoreCase) ||
				        p.Name.Contains("Nomor", StringComparison.OrdinalIgnoreCase)))
				.ToList();

			if (searchableProperties.Any())
			{
				filteredData = filteredData.Where(item => searchableProperties.Any(prop =>
				{
					var value = prop.GetValue(item)?.ToString();
					return !string.IsNullOrEmpty(value) && 
					       value.Contains(searchTerm, StringComparison.OrdinalIgnoreCase);
				}));
			}
		}

		if (customFilter != null)
		{
			filteredData = filteredData.Where(customFilter);
		}

		return Task.FromResult(filteredData.ToList());
	}

	public List<string> ExtractUniqueInvestigators<T>(List<T> data, Func<T, string> investigatorSelector) where T : class
	{
		if (data == null) return new List<string>();
		
		return data.Select(investigatorSelector)
			      .Where(x => !string.IsNullOrWhiteSpace(x))
			      .Distinct()
			      .OrderBy(x => x)
			      .ToList();
	}

	public async Task<bool> RefreshDataAfterAction(Func<Task<bool>> action, Func<Task> refreshCallback)
	{
		var success = await action();
		
		if (success)
		{
			await refreshCallback();
		}
		
		return success;
	}
}


