using Findora.Data;
using Findora.Enums;
using Findora.Models;
using Findora.Services.Interfaces;
using Findora.ViewModels.Admin;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Findora.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly AppDbContext _context;

        private readonly UserManager<ApplicationUser> _user;
        public DashboardService(AppDbContext context, UserManager<ApplicationUser> user)
        {
            _context = context;
            _user = user;
        }
        public async Task<AdminDashboardViewModel> GetSummaryAsync()
        {
            return new AdminDashboardViewModel
            {
                StudentsCount = (await _user.GetUsersInRoleAsync(AppRoles.Student)).Count,
                ReviewsCount = await _context.Reviews.CountAsync(),
                PlacesCount = await _context.Places.CountAsync(),

                ApprovedSuggestionsCount = await _context.PlaceSuggestions
                     .CountAsync(ps => ps.Status == PlaceSuggestionStatus.Approved),

                PendingSuggestionsCount = await _context.PlaceSuggestions
                     .CountAsync(ps => ps.Status == PlaceSuggestionStatus.Pending),

                RejectedSuggestionsCount = await _context.PlaceSuggestions
                     .CountAsync(ps => ps.Status == PlaceSuggestionStatus.Rejected),
            };
        }
    }
}
