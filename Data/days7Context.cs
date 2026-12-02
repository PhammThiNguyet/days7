using Microsoft.EntityFrameworkCore;

public class days7Context(DbContextOptions<days7Context> options) : DbContext(options)
{
    public DbSet<days7.Models.Genre> Genre { get; set; } = default!;
}
