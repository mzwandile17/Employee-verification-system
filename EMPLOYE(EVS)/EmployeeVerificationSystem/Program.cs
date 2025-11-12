using EmployeeVerificationSystemCore.Interfaces;
using EmployeeVerificationSystemApplication.Services;
using EmployeeVerificationSystemInfrastructure;
using EmployeeVerificationSystemInfrastructure.Repositories;
using EmployeeVerificationSystem.Helpers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Google.Cloud.Firestore;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using EmployeeVerificationSystemInfrastructure.FirestoreRepositories;
using Google.Cloud.Storage.V1;
using EmployeeVerificationSystemApplicationLayer.Services;
using EmployeeVerificationSystemWeb.BackgroundJobs;

var builder = WebApplication.CreateBuilder(args);

// ============================================================
// Load Configuration
// ============================================================
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

// ============================================================
// Firebase / Firestore Config
// ============================================================
string evsServiceAccountPath = builder.Configuration["Firebase:EVS:evsServiceAccountPath"];
string treasuryServiceAccountPath = builder.Configuration["Firebase:Treasury:treasuryServiceAccountPath"];
string evsProjectId = builder.Configuration["Firestore:EvsProjectId"];
string treasuryProjectId = builder.Configuration["Firestore:TreasuryProjectId"];

// Initialize Firebase
try
{
    FirebaseInitializer.Initialize(builder.Configuration);
}
catch (Exception ex)
{
    Console.Error.WriteLine($"[Startup] Firebase initialization failed: {ex.Message}");
    throw;
}

// ============================================================
// Firestore Provider (Singleton)
// ============================================================
builder.Services.AddSingleton(provider =>
{
    var config = provider.GetRequiredService<IConfiguration>();
    return new FirestoreProvider(
        config["Firebase:EVS:evsServiceAccountPath"],
        config["Firestore:EvsProjectId"],
        config["Firebase:Treasury:treasuryServiceAccountPath"],
        config["Firestore:TreasuryProjectId"]
    );
});

// ============================================================
// Google Cloud Storage Client (Singleton)
// ============================================================
builder.Services.AddSingleton(provider =>
{
    var config = provider.GetRequiredService<IConfiguration>();
    var credentialPath = Path.Combine(Directory.GetCurrentDirectory(), config["Firebase:GoogleCloud:CredentialsPath"]);
    if (!File.Exists(credentialPath))
        throw new FileNotFoundException($"Google Cloud credentials file not found: {credentialPath}");
    var credential = GoogleCredential.FromFile(credentialPath);
    return StorageClient.Create(credential);
});

// ============================================================
// Repositories (Scoped)
// ============================================================
builder.Services.AddScoped<IEmployeeRepository>(provider =>
{
    var firestoreProvider = provider.GetRequiredService<FirestoreProvider>();
    return new EmployeeRepository(firestoreProvider);
});

builder.Services.AddScoped<IApplicationRepository, ApplicationRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<IVerificationRepository, VerificationRepository>();
builder.Services.AddScoped<IAdminRepository, AdminRepository>();
builder.Services.AddScoped<IAuthRepository>(provider =>
    new AuthRepository(provider.GetRequiredService<FirestoreProvider>()));
builder.Services.AddScoped<ITreasuryEmployeeRepository>(provider =>
    new TreasuryEmployeeRepository(provider.GetRequiredService<FirestoreProvider>()));

// ============================================================
// Services (Scoped)
// ============================================================
builder.Services.AddScoped<EmployeeService>();
builder.Services.AddScoped<AdminService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<VerificationService>();
builder.Services.AddScoped<ApplicationService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<EmployeeSyncService>();
builder.Services.AddScoped<TreasuryEmployeeService>();
builder.Services.AddScoped<MaintenanceService>();

// ============================================================
// MVC, Authentication & Session
// ============================================================
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

builder.Services.AddAuthentication("CookieAuth")
    .AddCookie("CookieAuth", options =>
    {
        options.LoginPath = "/auth/login";
        options.LogoutPath = "/auth/logout";
        options.AccessDeniedPath = "/auth/login";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
    });

builder.Services.AddHttpContextAccessor();
builder.Services.AddAuthorization();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ============================================================
// Background Jobs
// ============================================================
// Firestore cleanup job
builder.Services.AddHostedService<FirestoreCleanupJob>();

// Ghost Employee Monitor
builder.Services.AddHostedService<GhostEmployeeMonitor>();

// ============================================================
// Build App
// ============================================================
var app = builder.Build();

// ============================================================
// Middleware Pipeline
// ============================================================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// ============================================================
// Default Route Configuration
// ============================================================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}"
);

app.MapRazorPages();

// Redirect root URL to login
app.MapGet("/", context =>
{
    context.Response.Redirect("/auth/login");
    return Task.CompletedTask;
});

// ============================================================
// Run App
// ============================================================
try
{
    app.Run();
}
catch (Exception ex)
{
    Console.Error.WriteLine($"[Startup] Application failed to start: {ex.Message}");
    throw;
}
