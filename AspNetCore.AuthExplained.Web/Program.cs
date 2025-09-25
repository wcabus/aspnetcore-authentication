using AspNetCore.AuthExplained.Authentication;
using AspNetCore.AuthExplained.Authentication.Core;
using AspNetCore.AuthExplained.Authentication.Cookies;
using AspNetCore.AuthExplained.Authentication.OpenIdConnect;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddMyAuthentication(options =>
    {
        options.DefaultScheme = "use-cookies";
        options.DefaultChallengeScheme = "use-oidc";
    })
    .AddCookie("use-cookies", options =>
    {
        options.Cookie.Name = "auth.explained";
    })
    .AddOpenIdConnect("use-oidc", options =>
    {
        options.Authority = "https://demo.duendesoftware.com/";
        
        options.ClientId = "interactive.confidential";
        options.ClientSecret = "secret";
        
        options.ResponseType = "code";
        
        options.Scope.Add("openid");
        options.Scope.Add("profile");
        options.Scope.Add("email");
        options.Scope.Add("offline_access");
        
        options.SaveTokens = true;
        options.GetClaimsFromUserInfoEndpoint = true;
        options.MapInboundClaims = false;
    });

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseMyAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
