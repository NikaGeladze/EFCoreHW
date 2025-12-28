using System.ComponentModel.DataAnnotations;

namespace EFCoreHW.Entities;

public class Studios
{
    [Key]
    public int StudioID { get; set; }
    public string Studio { get; set; } = null!;
    
    public ICollection<Film> Films { get; set; } = new List<Film>();
}
