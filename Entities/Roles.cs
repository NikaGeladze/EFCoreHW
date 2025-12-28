using System.ComponentModel.DataAnnotations;

namespace EFCoreHW.Entities;

public class Roles
{
    [Key]
    public int RoleID { get; set; }
    public string? Role { get; set; }

    public int? FilmID { get; set; }
    public Film? Film { get; set; }
    public int? ActorID { get; set; }
    public Actor? Actor { get; set; }
}
