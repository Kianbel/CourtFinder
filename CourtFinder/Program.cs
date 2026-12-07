using CourtFinder.Components;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped(_ =>
{
    var url = builder.Configuration["Supabase:Url"]
        ?? throw new InvalidOperationException("Supabase:Url is not configured.");
    var key = builder.Configuration["Supabase:AnonKey"]
        ?? throw new InvalidOperationException("Supabase:AnonKey is not configured.");
    return new Supabase.Client(url, key, new Supabase.SupabaseOptions { AutoRefreshToken = true });
});
builder.Services.AddScoped<CourtFinder.Services.CourtService>();
builder.Services.AddScoped<CourtFinder.Services.SupabaseGate>();
builder.Services.AddScoped<CourtFinder.Services.AuthService>();
builder.Services.AddScoped<CourtFinder.Services.OwnerCourtService>();
builder.Services.AddScoped<CourtFinder.Services.ReviewService>();

// Hosts like Render/Azure terminate HTTPS at a reverse proxy and forward plain HTTP to the app.
// Trust the forwarded headers so the app knows the original scheme/host.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

var app = builder.Build();

app.UseForwardedHeaders();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStatusCodePagesWithRedirects("/not-found");

// The proxy already enforces HTTPS in production; redirecting here too can cause redirect loops.
if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();