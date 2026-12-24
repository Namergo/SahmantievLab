using backend.Data;
using backend.Models;
using backend.Dtos;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class RequestService : IRequestService
{
    private readonly AppDbContext _db;

    public RequestService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<AnalysisRequest>> GetAllAsync()
    {
        return await _db.AnalysisRequests
            .AsNoTracking()
            .Include(r => r.StatusNavigation)
            .OrderBy(r => r.Id)
            .ToListAsync();
    }

    public async Task<AnalysisRequest?> GetByIdAsync(int id)
    {
        return await _db.AnalysisRequests
            .Include(r => r.StatusNavigation)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<AnalysisRequest> CreateAsync(
        CreateAnalysisRequestDto dto,
        int createdByUserId)
    {
        int nextNumber = 104;

        var previousNumber = await _db.AnalysisRequests
            .OrderByDescending(r => r.Id)
            .Select(r => r.Number)
            .FirstOrDefaultAsync();

        if (!string.IsNullOrEmpty(previousNumber) &&
            previousNumber.StartsWith("А-") &&
            int.TryParse(previousNumber[2..], out int lastNumber))
        {
            nextNumber = Math.Max(104, lastNumber + 1);
        }

        var newStatus = await _db.RequestStatuses
            .SingleAsync(s => s.Code == "New");

        var request = new AnalysisRequest
        {
            Number = $"А-{nextNumber}",
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            CampaignId = dto.CampaignId,
            CreatedByUserId = createdByUserId,
            StatusId = newStatus.Id,
            StatusNavigation = newStatus,
            AssigneeUserId = null,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _db.AnalysisRequests.Add(request);

        await _db.SaveChangesAsync();

        return request;
    }

    public async Task AssignAnalystAsync(
        AnalysisRequest request,
        int assigneeUserId)
    {
        request.AssigneeUserId = assigneeUserId;

        await _db.SaveChangesAsync();
    }

    public async Task ChangeStatusAsync(
        AnalysisRequest request,
        string status)
    {
        var statusRecord = await _db.RequestStatuses
            .SingleAsync(s => s.Code == status);

        request.StatusId = statusRecord.Id;
        request.StatusNavigation = statusRecord;

        await _db.SaveChangesAsync();
    }

    public async Task<bool> UserExistsAsync(int userId)
    {
        return await _db.Users.AnyAsync(u => u.Id == userId);
    }

    public async Task<bool> CampaignExistsAsync(int campaignId)
    {
        return await _db.Campaigns.AnyAsync(c => c.Id == campaignId);
    }

    public async Task<bool> UserHasRoleAsync(int userId, string role)
    {
        return await _db.Users.AnyAsync(
            u => u.Id == userId &&
                 u.RoleNavigation != null &&
                 u.RoleNavigation.Name == role
        );
    }
}