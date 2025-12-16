using Microsoft.EntityFrameworkCore;
using NpsExclusionApp.Shared.Models;

namespace NpsExclusionApp.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<ExclusionRequest> ExclusionRequests { get; set; } = null!;
        public DbSet<Attachment> Attachments { get; set; } = null!;
        public DbSet<Comment> Comments { get; set; } = null!;
        public DbSet<Vote> Votes { get; set; } = null!;
    }
}
