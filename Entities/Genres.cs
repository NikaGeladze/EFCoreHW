using System.ComponentModel.DataAnnotations;

namespace EFCoreHW.Entities;

public class Genres
{
    [Key]
    public int GenreID { get; set; }
    public string Genre { get; set; } = null!;
    
    public ICollection<Film> Films { get; set; } = new List<Film>();
}
