using System.ComponentModel.DataAnnotations;

namespace EFCoreHW.Entities;

public class Certificates
{
    [Key]
    public int CertificateID { get; set; }
    public string Certificate { get; set; } = null!;

    public ICollection<Film> Films { get; set; } = new List<Film>();
}
