using System.ComponentModel.DataAnnotations;

namespace EFCoreHW.Entities;

public class Languages
{
    [Key]
    public int LanguageID { get; set; }
    public string Language { get; set; } = null!;
    
    public ICollection<Film> Films { get; set; } = new List<Film>();
}
