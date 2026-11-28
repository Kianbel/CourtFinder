using CourtFinder.Components;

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

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStatusCodePagesWithRedirects("/not-found");

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
