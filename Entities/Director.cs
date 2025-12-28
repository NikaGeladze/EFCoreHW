namespace EFCoreHW.Entities;

public class Director
{
    public int DirectorID { get; set; }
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

    public ICollection<Film> Films { get; set; } = new List<Film>();
}