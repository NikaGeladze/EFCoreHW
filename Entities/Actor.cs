
using System.ComponentModel.DataAnnotations;

namespace EFCoreHW.Entities;

public class Actor
{
    public int ActorID { get; set; }
    public string FirstName { get; set; } = null!;
    public string? FamilyName { get; set; }
    public DateTime? DoB { get; set; }
    public DateTime? DoD { get; set; }
    public string? Gender { get; set; }

    public string FullName
    {
        get => FirstName + (string.IsNullOrEmpty(FamilyName) ? "" : " " + FamilyName);
        set => FullName = value;
    }

    public ICollection<Roles> Roles { get; set; } = new List<Roles>();
}
