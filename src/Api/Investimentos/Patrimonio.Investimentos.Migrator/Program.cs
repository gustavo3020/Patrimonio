using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Patrimonio.Investimentos.Infrastructure;
using Patrimonio.Investimentos.Infrastructure.Persistence;

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration.AddUserSecrets<Program>();

builder.Services.AddInvestimentosInfrastructure(builder.Configuration);

using var host = builder.Build();

using var scope = host.Services.CreateScope();

var context = scope.ServiceProvider.GetRequiredService<InvestimentosDbContext>();

await context.Database.MigrateAsync();
