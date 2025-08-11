using ProductCatalogAPI.Models.Mappings;
using Serilog;
using ProductCatalogAPI.Extensions;

var builder = WebApplication.CreateBuilder(args);

// lOGGING SERILOG
var logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console()
    .CreateLogger();

builder.Logging.ClearProviders();
builder.Logging.AddSerilog(logger);

// ADD SWAGGER WITH JWT
builder.Services.AddSwaggerWithJwt();

// INJECT EF + PERSISTENCE
builder.Services.AddPersistence(builder.Configuration);

// CONTROLLERS
builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();

// 5) INJECT SERVICES
builder.Services.AddServices();

// 5) INJECT REPOSITORIES
builder.Services.AddRepositories();

// 6) INJECT MIDDLEWARES
builder.Services.AddCustomMiddlewares();

builder.Services.AddAutoMapper(typeof(AutoMapperProfiles));

// INJECT UTILITIES
builder.Services.AddUtilities();

// 7) INJECT AUTHENTICATION
builder.Services.AddJwtAuthentication(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// USE CUSTOM MIDDLEWARES
app.UseCustomMiddlewares();

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
