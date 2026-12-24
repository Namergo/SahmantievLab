namespace backend.Models;

public class AppRole
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    public ICollection<AppUser> Users { get; set; }
        = new List<AppUser>();
}