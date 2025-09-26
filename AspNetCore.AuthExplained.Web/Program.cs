using AspNetCore.AuthExplained.Authentication;
using AspNetCore.AuthExplained.Authentication.Core;
using AspNetCore.AuthExplained.Authentication.Cookies;
using AspNetCore.AuthExplained.Authentication.OpenIdConnect;
using AspNetCore.AuthExplained.Web;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddMyAuthentication(options =>
    {
        options.DefaultScheme = AuthenticationSchemes.Cookies;
        options.DefaultChallengeScheme = AuthenticationSchemes.IdentityServer;
    })
    .AddCookie(AuthenticationSchemes.Cookies, options =>
    {
        options.Cookie.Name = "auth.explained";
    })
    .AddOpenIdConnect(AuthenticationSchemes.IdentityServer, options =>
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
        
        options.TokenValidationParameters.NameClaimType = "name";
        options.TokenValidationParameters.RoleClaimType = "role";
    })
    .AddOpenIdConnect(AuthenticationSchemes.EntraID, options =>
    {
        var configSection = builder.Configuration.GetSection("EntraID");

        options.Authority = $"https://login.microsoftonline.com/{configSection.GetValue<string>("TenantId")}/v2.0";
        options.ClientId = configSection.GetValue<string>("ClientId"); 
        options.ClientSecret = configSection.GetValue<string>("ClientSecret");
        
        options.ResponseType = "code";
        
        options.Scope.Add("openid");
        options.Scope.Add("profile");
        options.Scope.Add("email");
        options.Scope.Add("offline_access");
        
        options.SaveTokens = true;
        options.GetClaimsFromUserInfoEndpoint = true;
        options.MapInboundClaims = false;
        
        options.TokenValidationParameters.NameClaimType = "name";
        options.TokenValidationParameters.RoleClaimType = "role";
        
        options.CallbackPath = "/signin-entra-id";
        options.SignedOutCallbackPath = "/signout-callback-entra-id";
        options.RemoteSignOutPath = "/signout-entra-id";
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
