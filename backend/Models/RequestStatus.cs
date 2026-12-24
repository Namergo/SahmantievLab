namespace backend.Models;

public class RequestStatus
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string DisplayName { get; set; } = "";

    public ICollection<AnalysisRequest> AnalysisRequests { get; set; }
        = new List<AnalysisRequest>();
}