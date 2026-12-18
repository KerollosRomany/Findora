using Findora.Data;
using Findora.Services.Interfaces;
using Findora.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Findora.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles =AppRoles.Admin)]
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboard;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboard = dashboardService;
        }
        public async Task<IActionResult> Index()
        {
            var summary = await _dashboard.GetSummaryAsync();
            return View(summary);
        }
    }
}
