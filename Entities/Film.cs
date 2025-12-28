namespace EFCoreHW.Entities;

public class Film
{
    public int FilmID { get; set; }
    public string Title { get; set; } = null!;
    public DateTime? ReleaseDate { get; set; }
    public int? DirectorID { get; set; }
    public Director? Director { get; set; }
    public int? StudioID { get; set; }
    public Studios? Studio { get; set; }
    public string? Review { get; set; }
    public int? CountryID { get; set; }
    public Countries? Country { get; set; }
    public int? LanguageID { get; set; }
    public Languages? Language { get; set; }
    public int? GenreID { get; set; }
    public Genres? Genre { get; set; }
    public short? RunTimeMinutes { get; set; }
    public int? CertificateID { get; set; }
    public Certificates? Certificate { get; set; }
    public long? BudgetDollars { get; set; }
    public long? BoxOfficeDollars { get; set; }
    public byte? OscarNominations { get; set; }
    public byte? OscarWins { get; set; }

    public ICollection<Roles> Roles { get; set; } = new List<Roles>();
}
