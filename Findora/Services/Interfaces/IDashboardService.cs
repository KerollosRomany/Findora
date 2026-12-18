using Findora.ViewModels.Admin;

namespace Findora.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<AdminDashboardViewModel> GetSummaryAsync();
    }
}
