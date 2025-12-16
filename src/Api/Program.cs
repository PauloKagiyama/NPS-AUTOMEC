using System;
using System.Net.Http.Headers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using NpsExclusionApp.Api.Data;
using NpsExclusionApp.Api.Services;

var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()
    .ConfigureAppConfiguration((context, config) =>
    {
        config.AddJsonFile("local.settings.json", optional: true, reloadOnChange: true)
              .AddEnvironmentVariables();
    })
    .ConfigureServices((context, services) =>
    {
        var configuration = context.Configuration;

        var conn = configuration.GetConnectionString("Postgres")
                   ?? configuration["ConnectionStrings__Postgres"];

        if (string.IsNullOrWhiteSpace(conn))
            throw new InvalidOperationException("ConnectionStrings__Postgres não configurada.");

        // Registrar factory segura para Azure Functions (evita consumir scoped em singleton)
        services.AddPooledDbContextFactory<AppDbContext>(options =>
        {
            options.UseNpgsql(conn, npgsql =>
            {
                npgsql.EnableRetryOnFailure();
            });
        }, poolSize: 32);

        var supabaseUrl = configuration["SUPABASE_URL"];
        var supabaseKey = configuration["SUPABASE_SERVICE_KEY"];
        var supabaseBucket = configuration["SUPABASE_BUCKET"] ?? "attachments";

        if (string.IsNullOrWhiteSpace(supabaseUrl) || string.IsNullOrWhiteSpace(supabaseKey))
            throw new InvalidOperationException("SUPABASE_URL ou SUPABASE_SERVICE_KEY não configurados.");

        services.AddHttpClient("supabase", client =>
        {
            client.BaseAddress = new Uri(supabaseUrl.TrimEnd('/'));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", supabaseKey);
        });

        services.AddTransient(sp =>
            new SupabaseStorageService(
                sp.GetRequiredService<IHttpClientFactory>().CreateClient("supabase"),
                supabaseUrl,
                supabaseKey));

        services.AddSingleton<IConfiguration>(configuration);
    })
    .Build();

host.Run();
