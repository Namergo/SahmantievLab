using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models;

public class AppUser
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Login { get; set; } = "";
    public string PasswordHash { get; set; } = "";

    public int RoleId { get; set; }
    public AppRole? RoleNavigation { get; set; }

    [NotMapped]
    public string Role => RoleNavigation?.Name ?? "";

    public ICollection<AnalysisRequest> CreatedRequests { get; set; }
        = new List<AnalysisRequest>();

    public ICollection<AnalysisRequest> AssignedRequests { get; set; }
        = new List<AnalysisRequest>();
}