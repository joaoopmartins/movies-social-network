using ESTG_Movies_Social_Network.Areas.Identity.Data;
using ESTG_Movies_Social_Network.Data;
using ESTG_Movies_Social_Network.Models;
using ESTG_Movies_Social_Network.Services;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var identityConnection = builder.Configuration.GetConnectionString("ESTG_Movies_Social_NetworkContextConnection")
    ?? throw new InvalidOperationException("Identity connection string not configured.");

var moviesConnection = builder.Configuration.GetConnectionString("Movies_Db")
    ?? throw new InvalidOperationException("Movies connection string not configured.");

builder.Services.AddDbContext<ESTG_Movies_Social_NetworkContext>(options =>
    options.UseSqlServer(identityConnection));
builder.Services.AddDbContext<MoviesSocialNetworkDbContext>(options =>
    options.UseSqlServer(moviesConnection));

builder.Services.AddDefaultIdentity<ESTG_Movies_Social_NetworkUser>(options =>
    options.SignIn.RequireConfirmedAccount = builder.Configuration.GetValue("Identity:RequireConfirmedAccount", true))
    .AddEntityFrameworkStores<ESTG_Movies_Social_NetworkContext>();

builder.Services.AddHttpClient<TmdbService>(client =>
{
    client.BaseAddress = new Uri("https://api.themoviedb.org/3/");
    client.Timeout = TimeSpan.FromSeconds(15);
});
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

if (app.Configuration.GetValue<bool>("Database:Initialize"))
{
    using var scope = app.Services.CreateScope();
    var identity = scope.ServiceProvider.GetRequiredService<ESTG_Movies_Social_NetworkContext>();
    var movies = scope.ServiceProvider.GetRequiredService<MoviesSocialNetworkDbContext>();

    for (var attempt = 1; ; attempt++)
    {
        try
        {
            await identity.Database.EnsureCreatedAsync();
            await movies.Database.EnsureCreatedAsync();
            await movies.Database.ExecuteSqlRawAsync(
                "IF COL_LENGTH(N'dbo.List', N'IsPublic') IS NULL " +
                "ALTER TABLE [dbo].[List] ADD [IsPublic] bit NOT NULL CONSTRAINT [DF_List_IsPublic] DEFAULT (0);");
            break;
        }
        catch (SqlException) when (attempt < 60)
        {
            app.Logger.LogWarning("Waiting for SQL Server. Attempt {Attempt}/60.", attempt);
            await Task.Delay(TimeSpan.FromSeconds(2));
        }
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;
        await context.Response.WriteAsync("An error occurred.");
    }));
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Movie}/{action=IndexMovies}/{id?}");
app.MapRazorPages();
app.Run();
