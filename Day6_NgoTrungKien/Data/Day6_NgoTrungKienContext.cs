using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
public class Day6_NgoTrungKienContext(DbContextOptions<Day6_NgoTrungKienContext> options) : IdentityDbContext(options)
{
    public DbSet<Day6_NgoTrungKien.Models.Product> Product { get; set; } = default!;
}
