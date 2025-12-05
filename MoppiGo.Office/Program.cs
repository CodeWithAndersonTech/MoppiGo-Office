using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Session yönetimi için servisleri ekle
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
})
.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
{
    options.LoginPath = "/partner/login";
    options.LogoutPath = "/partner/logout";
    options.AccessDeniedPath = "/partner/login";
})
.AddGoogle(GoogleDefaults.AuthenticationScheme, options =>
{
    var googleClientId = builder.Configuration["Authentication:Google:ClientId"];
    var googleClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
    
    if (!string.IsNullOrEmpty(googleClientId) && !string.IsNullOrEmpty(googleClientSecret))
    {
        options.ClientId = googleClientId;
        options.ClientSecret = googleClientSecret;
    }
    else
    {
        // Development defaults - replace with actual credentials
        options.ClientId = "YOUR_GOOGLE_CLIENT_ID";
        options.ClientSecret = "YOUR_GOOGLE_CLIENT_SECRET";
    }
    
    options.CallbackPath = "/partner/external-login-callback";
    options.SaveTokens = true;
})
.AddOpenIdConnect("Apple", options =>
{
    options.Authority = "https://appleid.apple.com";
    options.ClientId = builder.Configuration["Authentication:Apple:ClientId"] ?? "YOUR_APPLE_CLIENT_ID";
    options.CallbackPath = "/partner/external-login-callback";
    options.ResponseType = "code id_token";
    options.Scope.Add("email");
    options.Scope.Add("name");
    options.SaveTokens = true;
    options.UsePkce = true;
    
    // Apple requires specific configuration
    options.TokenValidationParameters.ValidateIssuer = false;
    
    options.Events = new Microsoft.AspNetCore.Authentication.OpenIdConnect.OpenIdConnectEvents
    {
        OnAuthorizationCodeReceived = context =>
        {
            return Task.CompletedTask;
        }
    };
});

var app = builder.Build();

// Configure the HTTP request pipeline.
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

app.MapGet("/", context =>
{
    context.Response.Redirect("/partner/login");    
    return Task.CompletedTask;
});

// 🔹 Varsayılan rotayı Partner.Login olarak ayarla
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=partner}/{action=login}/{id?}");

app.Run();