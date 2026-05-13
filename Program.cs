using System.Data;
using DabManager.SingleRun.Infrastructure;
using DabManager.SingleRun.Modules.Identity.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DabManagerDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = false;
        options.User.RequireUniqueEmail = false;
    })
    .AddEntityFrameworkStores<DabManagerDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

builder.Services.AddControllersWithViews();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DabManagerDbContext>();

    // This project is usually run as a demo with EnsureCreated(), not migrations.
    // If an older dabmanager-singlerun.db already exists, EnsureCreated() will not add
    // the new Identity/dashboard tables and the app can appear to reload forever while
    // startup/login keeps failing. In Development we safely rebuild that incompatible
    // local demo database so the dashboard opens immediately.
    await EnsureDemoDatabaseReadyAsync(db, app.Environment);
    await DemoDataSeeder.SeedAsync(scope.ServiceProvider);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

// Swagger UI for the simple microservice/API test endpoints.
// Open: http://localhost:5200/swagger
app.UseSwagger();
app.UseSwaggerUI();

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

static async Task EnsureDemoDatabaseReadyAsync(DabManagerDbContext db, IWebHostEnvironment environment)
{
    await db.Database.EnsureCreatedAsync();

    if (await HasRequiredTablesAsync(db))
    {
        return;
    }

    if (!environment.IsDevelopment())
    {
        throw new InvalidOperationException(
            "The database schema is incomplete. Recreate the database or add migrations before running in production.");
    }

    await db.Database.EnsureDeletedAsync();
    await db.Database.EnsureCreatedAsync();
}

static async Task<bool> HasRequiredTablesAsync(DabManagerDbContext db)
{
    var requiredTables = new[]
    {
        "Compte",
        "Role",
        "CompteRole",
        "Banks",
        "Accounts",
        "Cards",
        "Dabs",
        "Transactions",
        "AuditLogs"
    };

    var connection = db.Database.GetDbConnection();
    var shouldClose = connection.State == ConnectionState.Closed;

    if (shouldClose)
    {
        await connection.OpenAsync();
    }

    try
    {
        foreach (var table in requiredTables)
        {
            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT name FROM sqlite_master WHERE type = 'table' AND name = $table";

            var tableParameter = command.CreateParameter();
            tableParameter.ParameterName = "$table";
            tableParameter.Value = table;
            command.Parameters.Add(tableParameter);

            var result = await command.ExecuteScalarAsync();
            if (result is null)
            {
                return false;
            }
        }

        return true;
    }
    finally
    {
        if (shouldClose)
        {
            await connection.CloseAsync();
        }
    }
}
