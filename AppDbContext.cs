using System.Data.Entity;

public class AppDbContext : DbContext
{
    public AppDbContext() : base("name=ConexionDB")
    {
    }

    public DbSet<Productos> Productos { get; set; }
}

