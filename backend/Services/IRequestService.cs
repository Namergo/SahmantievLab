using backend.Models;
using backend.Dtos;

namespace backend.Services;

public interface IRequestService
{
    Task<IReadOnlyList<AnalysisRequest>> GetAllAsync();

    Task<AnalysisRequest?> GetByIdAsync(int id);

    Task<AnalysisRequest> CreateAsync(
        CreateAnalysisRequestDto dto,
        int createdByUserId
    );

    Task AssignAnalystAsync(
        AnalysisRequest request,
        int assigneeUserId
    );

    Task ChangeStatusAsync(
        AnalysisRequest request,
        string status
    );

    Task<bool> UserExistsAsync(int userId);

    Task<bool> UserHasRoleAsync(int userId, string role);

    Task<bool> CampaignExistsAsync(int campaignId);
}
