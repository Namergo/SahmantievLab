
using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public class ChangeStatusDto
{
    [Required]
    public string Status { get; set; } = "";
}
