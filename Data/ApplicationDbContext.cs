using Microsoft.EntityFrameworkCore;
using Fileuploading.Models;

namespace Fileuploading.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<FileModel> Files { get; set; }
    }
}
