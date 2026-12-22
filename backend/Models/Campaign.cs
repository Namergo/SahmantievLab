namespace backend.Models;

public class Campaign
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    public ICollection<AnalysisRequest> AnalysisRequests { get; set; }
        = new List<AnalysisRequest>();
}
