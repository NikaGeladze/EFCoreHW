using System.ComponentModel.DataAnnotations;

namespace EFCoreHW.Entities;

public class Countries
{
    [Key]
    public int CountryID { get; set; }
    public string Country { get; set; } = null!;
    
    public ICollection<Film> Films { get; set; } = new List<Film>();
}
