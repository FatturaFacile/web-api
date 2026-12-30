// <copyright file="PostgresContextFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Observability;

/// <summary>Makes PostgreSQL contexts for a connection string, over the services of a test database.</summary>
/// <param name="connectionString">The connection string.</param>
/// <param name="services">The services of a scope.</param>
public sealed class PostgresContextFactory(string connectionString, IServiceProvider services) : IDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext() =>
        new(
            new DbContextOptionsBuilder<ApplicationDbContext>().UseNpgsql(connectionString).UseApplicationServiceProvider(services).Options,
            services.GetRequiredService<ITenantProvider>(),
            services.GetRequiredService<ICompanyBranchProvider>());
}
