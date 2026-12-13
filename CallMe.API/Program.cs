using CallMe.API.Middleware;
using CallMe.Infrastructure.Data.Seed;
using CallMe.Infrastructure;
using CallMe.Application;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// CORS liberado só para as origens do front, lidas da configuração (Cors:AllowedOrigins)
const string FrontendCorsPolicy = "AllowFrontend";
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontendCorsPolicy, policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});


builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddOpenApi();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(
        builder.Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("'DefaultConnection' não encontrada.")
);

var app = builder.Build();

// Antes do exception handler: assim as respostas de erro (400/409/404) também levam os
// cabeçalhos CORS e o front consegue ler as mensagens de validação
app.UseCors(FrontendCorsPolicy);
app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "CallMe API v1");
    });

    // Contatos fictícios para avaliação (Seed:Enabled no appsettings.Development.json)
    if (app.Configuration.GetValue<bool>("Seed:Enabled"))
        await app.Services.SeedDevelopmentDataAsync();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
