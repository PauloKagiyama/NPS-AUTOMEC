using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;

namespace NpsExclusionApp.Api.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("local.settings.json", optional: true)
                .AddEnvironmentVariables();

            var config = builder.Build();

            var conn = config.GetConnectionString("Postgres") ?? config["ConnectionStrings__Postgres"];
            if (string.IsNullOrWhiteSpace(conn))
            {
                throw new InvalidOperationException("ConnectionStrings__Postgres não configurada para migrations.");
            }

            var options = new DbContextOptionsBuilder<AppDbContext>();
            options.UseNpgsql(conn);

            return new AppDbContext(options.Options);
        }
    }
}
