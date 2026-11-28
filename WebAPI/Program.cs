using BLL;
using BLL.Common;
using BLL.Identity;
using BLL.Services.Interfaces;
using Microsoft.AspNetCore.SignalR;
using Microsoft.OpenApi.Models;
using WebAPI.Hubs;
using WebAPI.Services.Implementations;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("CinemaDb")
    ?? throw new InvalidOperationException(
        "Connection string 'CinemaDb' is missing. Add it to the ConnectionStrings section of appsettings.json.");

var defaultAdmin = builder.Configuration.GetSection("DefaultAdmin").Get<DefaultAdminOptions>()
    ?? throw new InvalidOperationException("The DefaultAdmin section is missing from appsettings.json.");

builder.Services.AddControllers();
builder.Services.AddProblemDetails();

builder.Services.AddBusinessLogic(connectionString, builder.Configuration["AutoMapper:LicenseKey"]);

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = ".Cinema101.Api.Auth";
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<HubCallerUser>();
builder.Services.AddScoped<ICurrentUserService, HttpContextCurrentUserService>();

builder.Services.AddSignalR(options => options.AddFilter<CurrentUserHubFilter>());
builder.Services.AddSingleton<IChatNotifier, SignalRChatNotifier>();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Cinema 101 API",
        Version = "v1",
        Description = "REST API of Cinema 101: movies, actors, cast, users and movie chats. "
            + "Sign in with POST /api/account/login (or register). The API answers with an authentication cookie, "
            + "which the browser, and therefore Swagger UI, sends with every later request. "
            + "Live chat updates are available through the SignalR hub at " + ChatHub.Path + ".",
    });
    options.IncludeXmlComments(
        Path.Combine(AppContext.BaseDirectory, $"{typeof(Program).Assembly.GetName().Name}.xml"),
        includeControllerXmlComments: true);
});

var app = builder.Build();

await app.Services.SeedIdentityAsync(defaultAdmin);

app.UseExceptionHandler();
app.UseStatusCodePages();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseSwagger();
app.UseSwaggerUI(options => options.DocumentTitle = "Cinema 101 API");

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
app.MapControllers();
app.MapHub<ChatHub>(ChatHub.Path);

app.Run();
