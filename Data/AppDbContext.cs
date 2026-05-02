using Microsoft.EntityFrameworkCore;
using AstroNovaControl.Models;

namespace AstroNovaControl.Data;

public class AppDbContext : DbContext
{
    // Registro mis tablas en la base de datos
    public DbSet<Astronaut> Astronauts { get; set; }
    public DbSet<Spaceship> Spaceships { get; set; }
    public DbSet<Engineer> Engineers { get; set; }
    public DbSet<Mission> Missions { get; set; }
    public DbSet<ExplorationLog> ExplorationLogs { get; set; }

    // Configuro la ubicación de mi base de datos
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Le indico que use SQL Server y le doy el nombre de mi archivo de datos
        optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=AstroNovaDb;Trusted_Connection=True;");
    }
}