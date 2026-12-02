using HomeLab.Data;
using Microsoft.EntityFrameworkCore;

var migrate = args.Contains("--migrate");
var builder = WebApplication.CreateBuilder(args.Where(a => a != "--migrate").ToArray());
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<HomeLabContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("HomeLab"),
        sql => sql.EnableRetryOnFailure()));

var app = builder.Build();
if (migrate)
{
    using var scope = app.Services.CreateScope();
    var database = scope.ServiceProvider.GetRequiredService<HomeLabContext>();
    await database.Database.MigrateAsync();
    if (app.Configuration["CatalogReaderPassword"] is { Length: > 0 } password)
    {
        // SQL Server's CREATE LOGIN requires a literal. QUOTENAME safely quotes the bound value.
        await database.Database.ExecuteSqlInterpolatedAsync($"""
            DECLARE @password nvarchar(128) = {password};
            IF SUSER_ID('homelab_reader') IS NULL
                BEGIN
                    DECLARE @statement nvarchar(400) = N'CREATE LOGIN homelab_reader WITH PASSWORD = ' + QUOTENAME(@password, '''');
                    EXEC (@statement);
                END;
            IF USER_ID('homelab_reader') IS NULL
                CREATE USER homelab_reader FOR LOGIN homelab_reader;
            IF IS_ROLEMEMBER('db_datareader', 'homelab_reader') = 0
                ALTER ROLE db_datareader ADD MEMBER homelab_reader;
            """);
    }
    return;
}

app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
