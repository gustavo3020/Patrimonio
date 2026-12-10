using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Patrimonio.Financas.Infrastructure;
using Patrimonio.Financas.Infrastructure.Persistence;
using Patrimonio.Investimentos.Infrastructure;
using Patrimonio.Investimentos.Infrastructure.Persistence;

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration.AddUserSecrets<Program>();

builder.Services.AddFinancasInfrastructure(builder.Configuration);
builder.Services.AddInvestimentosInfrastructure(builder.Configuration);

using var host = builder.Build();

using var scope = host.Services.CreateScope();

var financasContext = scope.ServiceProvider.GetRequiredService<FinancasDbContext>();
var investimentosContext = scope.ServiceProvider.GetRequiredService<InvestimentosDbContext>();

await financasContext.Database.MigrateAsync();
await investimentosContext.Database.MigrateAsync();
