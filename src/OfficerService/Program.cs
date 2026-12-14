using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using OfficerService.Data;
using OfficerService.Services;
using AgriConnect.Shared.Contracts;
using AgriConnect.Shared.Contracts.Messaging;
using AgriConnect.Shared.Contracts.Security;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddDbContext<OfficerDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Db")));

// shared library set-up
builder.Services.AddAgriConnectJwt(builder.Configuration);
builder.Services.AddAuthorization();
builder.Services.AddAdminEventPublisher(builder.Configuration);
builder.Services.AddPeerService(builder.Configuration, "FarmerService");

// my services (dependency injection)
var rules = builder.Configuration.GetSection("Compliance").Get<ComplianceOptions>() ?? new ComplianceOptions();
builder.Services.AddSingleton(rules);
builder.Services.AddScoped<IComplianceService, ComplianceService>();
builder.Services.AddScoped<IDecisionNotifier, DecisionNotifier>();
builder.Services.AddScoped<ICaseService, CaseService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    var scheme = new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
    };
    c.AddSecurityDefinition("Bearer", scheme);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement { { scheme, Array.Empty<string>() } });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var provider = scope.ServiceProvider;
    await Seeder.SeedAsync(provider.GetRequiredService<OfficerDbContext>(),
        provider.GetRequiredService<IComplianceService>(),
        provider.GetRequiredService<IAdminEventPublisher>());
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
