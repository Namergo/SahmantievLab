using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public class LoginDto
{
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Login { get; set; } = "";

    [Required]
    [StringLength(100)]
    public string Password { get; set; } = "";
}
