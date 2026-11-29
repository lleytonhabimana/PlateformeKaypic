
﻿using Microsoft.EntityFrameworkCore;
﻿using System.Net.Http;       
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using PlateformeKaypic.Data;
using PlateformeKaypic.Hubs;
using PlateformeKaypic.IdentityServer;
using PlateformeKaypic.Models;
using PlateformeKaypic.Repositories;
using PlateformeKaypic.Repositories.interfaces;
using PlateformeKaypic.Services;
using PlateformeKaypic.Settings;
using SendGrid.Extensions.DependencyInjection;
using Stripe;

var builder = WebApplication.CreateBuilder(args);

// --- CONFIGURATION DE LA BD ---
builder.Services.AddDbContext<KaypicDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("LocalSqlServerConnection"))
);
//Identity
builder.Services.AddIdentity<Users, IdentityRole>(options =>
{
    // Configuration des options de s�curit�
    options.SignIn.RequireConfirmedAccount = true;
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
})
 .AddEntityFrameworkStores<KaypicDbContext>()
 .AddDefaultUI()
 .AddDefaultTokenProviders();
// --- MVC + Services ---
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient("KaypicApi", client =>
{
    client.BaseAddress = new Uri("https://localhost:7054/");
});

// --- Injections des repositories concrets ---
builder.Services.AddScoped<PlayerRepository>();
builder.Services.AddScoped<TeamManagerRepository>();
builder.Services.AddScoped<TeamSeasonRepository>();
builder.Services.AddScoped<MessagingChatRepository>();
builder.Services.AddScoped<MessagingPersonaRepository>();
builder.Services.AddScoped<MessagingChatPersonaRepository>();
builder.Services.AddScoped<MessagingChatPersonaMessageRepository>();
builder.Services.AddScoped<MessagingMediaRepository>();
builder.Services.AddScoped<NewsRepository>();


// --- Injections via interfaces (les vrais contrats utilisés par les contrôleurs) ---
builder.Services.AddScoped<IPlayerRepository, PlayerRepository>();
builder.Services.AddScoped<ITeamManagerRepository, TeamManagerRepository>();
builder.Services.AddScoped<ITeamSeasonRepository, TeamSeasonRepository>();
builder.Services.AddScoped<IMessagingPersonaRepository, MessagingPersonaRepository>();
builder.Services.AddScoped<IMessagingChatRepository, MessagingChatRepository>();
builder.Services.AddScoped<IMessagingChatPersonaRepository, MessagingChatPersonaRepository>();
builder.Services.AddScoped<IMessagingChatPersonaMessageRepository, MessagingChatPersonaMessageRepository>();
builder.Services.AddScoped<IMessagingMediaRepository, MessagingMediaRepository>();
builder.Services.AddScoped<INewsRepository, NewsRepository>();
builder.Services.AddScoped<IMessagingChatPersonaMessageRepository, MessagingChatPersonaMessageRepository>();



//Duende Server
builder.Services.AddIdentityServer(options =>
{
    options.Events.RaiseErrorEvents = true;
    options.Events.RaiseInformationEvents = true;
    options.Events.RaiseFailureEvents = true;
    options.Events.RaiseSuccessEvents = true;
    options.EmitStaticAudienceClaim = true;
})
.AddAspNetIdentity<Users>()
.AddDeveloperSigningCredential()
.AddInMemoryIdentityResources(Config.IdentityResources)
.AddInMemoryApiScopes(Config.ApiScopes)
.AddInMemoryApiResources(Config.ApiResources)
.AddInMemoryClients(Config.Clients);

// --- Swagger ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Mon API", Version = "v1" });
    c.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.OAuth2,
        Flows = new OpenApiOAuthFlows
        {
            AuthorizationCode = new OpenApiOAuthFlow
            {
                AuthorizationUrl = new Uri("https://localhost:44345/connect/authorize"),
                TokenUrl = new Uri("https://localhost:44345/connect/token"),
                Scopes = new Dictionary<string, string>
 {
 { "api1", "API" },
 { "openid", "Identité" },
 { "profile", "Profil" }
 }
            }
        }
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
 {
 {
 new OpenApiSecurityScheme
 {
 Reference = new OpenApiReference
 {
 Id = "oauth2",
Type = ReferenceType.SecurityScheme
 }
 },
 new[] { "api1" }
 }
 });
});
//--------------------------------------
// Authentication JWT (pour API)
//--------------------------------------
builder.Services.AddAuthentication()
.AddJwtBearer("Bearer", options =>
{
    options.Authority = "https://localhost:44345";
    options.Audience = "api1";
    options.RequireHttpsMetadata = false;
    options.TokenValidationParameters = new()
    {
        ValidateAudience = false
    };
});

//--------------------------------------
// Cookie Authentication (IMPORTANT !)
// Empêche redirectUrl=null
//--------------------------------------
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.LogoutPath = "/Identity/Account/Logout";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

//--------------------------------------
// CORS pour Swagger
//--------------------------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSwagger", policy =>
    {
        policy
        .AllowAnyHeader()
        .AllowAnyMethod()
        .WithOrigins("https://localhost:44345")
        .AllowCredentials();
    });
});

// Sessions
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.Name = ".Kaypic.Session";
});
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();





//Authetication2facteurs

builder.Services.Configure<SendGridSettings>(builder.Configuration.GetSection("SendGridSettings"));



builder.Services.AddScoped<ISMSSenderService, SMSSenderService>();
builder.Services.Configure<TwilioSettings>(builder.Configuration.GetSection("TwilioSettings"));
    //.AddSpaStaticFiles(configuration => configuration.RootPath = "ClientApp/dist/ClientApp");
builder.Services.AddSendGrid(options => {
    options.ApiKey = builder.Configuration.GetSection("SendGridSettings")
    .GetValue<string>("ApiKey");
});
builder.Services.AddScoped<IEmailSender, EmailSenderService>();

builder.Services.AddAuthentication()
    .AddGoogle(googleOptions =>
    {
        googleOptions.ClientId = builder.Configuration.GetSection("GoogleAuthSettings").GetValue<string>("ClientId");
        googleOptions.ClientSecret = builder.Configuration.GetSection("GoogleAuthSettings").GetValue<string>("ClientSecret");
    });

//Stripe
StripeConfiguration.ApiKey = builder.Configuration.GetSection("Stripe").GetValue<string>("SecretKey");
// SignalR
builder.Services.AddSignalR();
builder.Services.AddScoped<PlayerRepository>();
builder.Services.AddScoped<NewsRepository>();
builder.Services.AddScoped<ChatService>();

builder.Services.AddRazorPages();
var app = builder.Build();
// =======================
//  MIGRATIONS + SEED (DB + Identity + P3)
// =======================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    try
    {
        var context = services.GetRequiredService<KaypicDbContext>();

        // Appliquer toutes les migrations en une seule fois
        context.Database.Migrate();

        Console.WriteLine(">>> SEED P3: début");

        // 1) Assurer un TeamSeason
        var ts = await context.TeamSeasons
            .OrderByDescending(t => t.CreatedAt)
            .FirstOrDefaultAsync();

        if (ts == null)
        {
            ts = new TTeamSeason
            {
                TsStatus = "ac",
                TsChatKey = "general",
                TsName = "Équipe A - Saison 2025",
                CreatedAt = DateTime.UtcNow
            };

            context.TeamSeasons.Add(ts);
            await context.SaveChangesAsync();
        }

        var tsId = ts.TsId;

        // 2) Ajouter 2 events seulement si aucun event
        var hasEvents = await context.TEvents.AnyAsync();
        if (!hasEvents)
        {
            context.TEvents.AddRange(
                new TEvent
                {
                    TsId = tsId,
                    Titre = "Entraînement",
                    Debut = DateTime.Today.AddDays(1).AddHours(18),
                    Fin = DateTime.Today.AddDays(1).AddHours(20),
                    Lieu = "Gymnase",
                    Description = "Séance régulière"
                },
                new TEvent
                {
                    TsId = tsId,
                    Titre = "Match amical",
                    Debut = DateTime.Today.AddDays(3).AddHours(19),
                    Fin = DateTime.Today.AddDays(3).AddHours(21),
                    Lieu = "Aréna",
                    Description = "Match préparatoire"
                }
            );

            await context.SaveChangesAsync();
        }

        Console.WriteLine(">>> SEED P3: terminé");

        // =======================
        //  IDENTITY : ROLES + USERS
        // =======================
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        foreach (var role in new[] { "SuperAdmin", "Utilisateur", "Player", "Manager", "Admin" })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
                Console.WriteLine($"✔ Rôle créé : {role}");
            }
        }

        var userManager = services.GetRequiredService<UserManager<Users>>();

        // ---- ADMIN ----
        string adminEmail = "admin@test.com";
        string adminPassword = "Admin123!";

        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin == null)
        {
            admin = new Users
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var createAdmin = await userManager.CreateAsync(admin, adminPassword);
            if (createAdmin.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "Admin");
                Console.WriteLine("✔ Admin créé automatiquement");
            }
            else
            {
                Console.WriteLine("❌ Erreur création admin :");
                foreach (var e in createAdmin.Errors)
                    Console.WriteLine(" - " + e.Description);
            }
        }
        else
        {
            Console.WriteLine("ℹ Admin déjà existant");
        }

        // ---- PLAYER ----
        string playerEmail = "player@test.com";
        string playerPassword = "Player123!";

        var player = await userManager.FindByEmailAsync(playerEmail);
        if (player == null)
        {
            player = new Users
            {
                UserName = playerEmail,
                Email = playerEmail,
                EmailConfirmed = true
            };

            var createPlayer = await userManager.CreateAsync(player, playerPassword);
            if (createPlayer.Succeeded)
            {
                await userManager.AddToRoleAsync(player, "Player");
                Console.WriteLine("✔ Player créé automatiquement");
            }
            else
            {
                Console.WriteLine("❌ Erreur création player :");
                foreach (var e in createPlayer.Errors)
                    Console.WriteLine(" - " + e.Description);
            }
        }
        else
        {
            Console.WriteLine("ℹ Player déjà existant");
        }

        // ---- MANAGER ----
        string managerEmail = "manager@test.com";
        string managerPassword = "Manager123!";

        var manager = await userManager.FindByEmailAsync(managerEmail);
        if (manager == null)
        {
            manager = new Users
            {
                UserName = managerEmail,
                Email = managerEmail,
                EmailConfirmed = true
            };

            var createManager = await userManager.CreateAsync(manager, managerPassword);
            if (createManager.Succeeded)
            {
                await userManager.AddToRoleAsync(manager, "Manager");
                Console.WriteLine("✔ Manager créé automatiquement");
            }
            else
            {
                Console.WriteLine("❌ Erreur création manager :");
                foreach (var e in createManager.Errors)
                    Console.WriteLine(" - " + e.Description);
            }
        }
        else
        {
            Console.WriteLine("ℹ Manager déjà existant");
        }
        //Partie
        if (!context.Memberships.Any())
        {
            context.Memberships.AddRange(
             new MembershipEntity { Membership = "Basic", Rate = 100, Quantity = 1, ImagePath = "/img/basic.jpg" },
                     new MembershipEntity { Membership = "Standard", Rate = 200, Quantity = 1, ImagePath = "/img/standard.jpg" },
                     new MembershipEntity { Membership = "Premium", Rate = 300, Quantity = 1, ImagePath = "/img/premium.jpg" }
            );

            context.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erreur lors de l'initialisation de la base de données : {ex.Message}");
    }

}

// --- Pipeline HTTP ---
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();

// CORS
app.UseCors("AllowSwagger");

// COOKIE → Identity → IdentityServer
app.UseCookiePolicy();
app.UseIdentityServer();
app.UseAuthentication();
app.UseAuthorization();

app.UseStaticFiles();
app.UseSession();

app.MapStaticAssets();
app.MapRazorPages();

app.MapHub<LearningHub>("/learningHub");
app.MapHub<WebRTCHub>("/webRTCHub");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();