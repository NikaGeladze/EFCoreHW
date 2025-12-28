namespace EFCoreHW;

using Entities;
using Microsoft.EntityFrameworkCore;

public class MoviesDbContext : DbContext
{
    public DbSet<Actor> Actor { get; set; } = null!;
    public DbSet<Director> Director { get; set; } = null!;
    public DbSet<Certificates> Certificate { get; set; } = null!;
    public DbSet<Countries> Country { get; set; } = null!;
    public DbSet<Genres> Genre { get; set; } = null!;
    public DbSet<Languages> Language { get; set; } = null!;
    public DbSet<Studios> Studio { get; set; } = null!;
    public DbSet<Film> Film { get; set; } = null!;
    public DbSet<Roles> Role { get; set; } = null!;

    private string connectionString =
        "Server=localhost,1433;Database=MoviesEFCORE;User Id=sa;Password=NikaSQL!123;TrustServerCertificate=True";

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(connectionString);
    }

}
