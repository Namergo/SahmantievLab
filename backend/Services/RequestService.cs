
using backend.Models;
using backend.Dtos;

namespace backend.Services;

public class RequestService : IRequestService
{
    private readonly List<AnalysisRequest> _requests = new();

    private int _nextId = 1;
    private int _nextNumber = 104;

    public IReadOnlyList<AnalysisRequest> GetAll()
    {
        return _requests.OrderBy(r => r.Id).ToList();
    }

    public AnalysisRequest? GetById(int id)
    {
        return _requests.FirstOrDefault(r => r.Id == id);
    }

    public AnalysisRequest Create(CreateAnalysisRequestDto dto, int createdByUserId)
    {
        var request = new AnalysisRequest
        {
            Id = _nextId++,
            Number = $"А-{_nextNumber++}",
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            CampaignId = dto.CampaignId,
            CreatedByUserId = createdByUserId,
            Status = "New",
            AssigneeUserId = null
        };

        _requests.Add(request);

        return request;
    }

    public void AssignAnalyst(AnalysisRequest request, int assigneeUserId)
    {
        request.AssigneeUserId = assigneeUserId;
    }

    public void ChangeStatus(AnalysisRequest request, string status)
    {
        request.Status = status;
    }
}
