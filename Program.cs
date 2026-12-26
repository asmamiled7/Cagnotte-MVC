using Cagnotte.Models.Data;
using Microsoft.EntityFrameworkCore;
using Cagnotte.Repositories;
using Cagnotte.Repositories.Interfaces;
using Cagnotte.Services;
using Cagnotte.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.Cookies;
using Cagnotte.Models.MongoDB;
using MongoDB.Driver;
using MongoDB.Bson;
var builder = WebApplication.CreateBuilder(args);
// Enregistrement des contrôleurs et des vues Razor
builder.Services.AddScoped<IPasswordService, PasswordService>();
    
builder.Services.AddScoped<IUtilisateurRepository, UtilisateurRepository>();

builder.Services.AddScoped<IUtilisateurService, UtilisateurService>();
builder.Services.AddScoped<IDateLimiteService, DateLimiteService>();
builder.Services.AddScoped<ICagnotteRepository, CagnotteRepository>();
builder.Services.AddScoped<IParrainageRepository, ParrainageRepository>();
builder.Services.AddScoped<IParrainageService, ParrainageService>();
builder.Services.AddScoped<ICagnotteService, CagnotteService>();
builder.Services.AddScoped<IEmailService, EmailService>();

builder.Services.AddScoped<IFichierJointRepository, FichierJointRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
//builder.Services.AddScoped<IParrainageService, ParrainageService>();
builder.Services.AddScoped<IVirementRepository, VirementRepository>();
builder.Services.AddScoped<IVirementService, VirementService>();
builder.Services.AddScoped<IDistributionService, DistributionService>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<INotificationService, NotificationService>();

builder.Services.AddScoped<IDemandePrioritaireRepository,DemandePrioritaireRepository>();

builder.Services.AddScoped<IDemandePrioritaireService,DemandePrioritaireService>();

builder.Services.AddControllersWithViews();
// Configuration de l'authentification par cookies
builder.Services.AddAuthentication(
    CookieAuthenticationDefaults.AuthenticationScheme
)
.AddCookie(options =>
{
    options.LoginPath = "/Account/Connexion";
    options.AccessDeniedPath = "/Account/AccesRefuse";
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    options.SlidingExpiration = true;
});

// Configuration de SQL Server
builder.Services.AddDbContext<CagnotteDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Configuration MongoDB Atlas
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDB"));

builder.Services.AddSingleton<IMongoClient>(serviceProvider =>
{
    var settings = serviceProvider
        .GetRequiredService<
            Microsoft.Extensions.Options.IOptions<MongoDbSettings>>()
        .Value;

    return new MongoClient(settings.ConnectionString);
});

builder.Services.AddSingleton(serviceProvider =>
{
    var settings = serviceProvider
        .GetRequiredService<
            Microsoft.Extensions.Options.IOptions<MongoDbSettings>>()
        .Value;

    var client = serviceProvider.GetRequiredService<IMongoClient>();

    return client.GetDatabase(settings.DatabaseName);
});

var app = builder.Build();

// TEST TEMPORAIRE DE CONNEXION MONGODB
try
{
    var mongoDatabase = app.Services
        .GetRequiredService<IMongoDatabase>();

    await mongoDatabase.RunCommandAsync<BsonDocument>(
        new BsonDocument("ping", 1)
    );

    Console.WriteLine("==================================");
    Console.WriteLine("CONNEXION MONGODB REUSSIE !");
    Console.WriteLine("==================================");
}
catch (Exception ex)
{
    Console.WriteLine("==================================");
    Console.WriteLine("ERREUR DE CONNEXION MONGODB !");
    Console.WriteLine(ex.ToString());
    Console.WriteLine("==================================");
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
