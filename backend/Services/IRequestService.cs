
using backend.Models;
using backend.Dtos;

namespace backend.Services;

public interface IRequestService
{
    IReadOnlyList<AnalysisRequest> GetAll();

    AnalysisRequest? GetById(int id);

    AnalysisRequest Create(CreateAnalysisRequestDto dto, int createdByUserId);

    void AssignAnalyst(AnalysisRequest request, int assigneeUserId);

    void ChangeStatus(AnalysisRequest request, string status);
}
