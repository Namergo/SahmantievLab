namespace backend.Models;

public class AppUser
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Login { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "";

    public ICollection<AnalysisRequest> CreatedRequests { get; set; }
        = new List<AnalysisRequest>();

    public ICollection<AnalysisRequest> AssignedRequests { get; set; }
        = new List<AnalysisRequest>();
}
