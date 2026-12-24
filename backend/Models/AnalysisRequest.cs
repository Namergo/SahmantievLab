using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace backend.Models;

public class AnalysisRequest
{
    public int Id { get; set; }
    public string Number { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";

    [JsonIgnore]
    public int StatusId { get; set; }

    [JsonIgnore]
    public RequestStatus? StatusNavigation { get; set; }

    [NotMapped]
    public string Status => StatusNavigation?.Code ?? "";

    public int CampaignId { get; set; }
    public int CreatedByUserId { get; set; }
    public int? AssigneeUserId { get; set; }

    [JsonIgnore]
    public DateTimeOffset CreatedAt { get; set; }

    [JsonIgnore]
    public Campaign? Campaign { get; set; }

    [JsonIgnore]
    public AppUser? CreatedByUser { get; set; }

    [JsonIgnore]
    public AppUser? AssigneeUser { get; set; }
}