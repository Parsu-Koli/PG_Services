using Microsoft.EntityFrameworkCore;

namespace Data_Access_Layer.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
    }
}
