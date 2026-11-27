var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddOpenApi();
builder.Services.ConfigureSqlConnections(configuration);
builder.Services.AddDependencies();

builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorUI", policy =>
    {
        policy.WithOrigins("https://localhost:7172")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApi(
        builder.Configuration.GetSection("AzureAd"));

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(Permissions.CanView, p => p.RequireRole(Permissions.CanView, Permissions.CanEdit, Permissions.CanAdmin));
    options.AddPolicy(Permissions.CanEdit, p => p.RequireRole(Permissions.CanEdit, Permissions.CanAdmin));
    options.AddPolicy(Permissions.CanAdmin, p => p.RequireRole(Permissions.CanAdmin));
});

var app = builder.Build();

app.UseCors("BlazorUI");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapScalarApiReference();
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();