// <copyright file="LegacyLedgerUpgrade.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Accounting;
using FatturaFacile.Domain.Common;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Infrastructure.Accounting;

/// <summary>
/// Moves the legacy general ledger rows of every tenant of the offline database into the module ledger: the desktop session tenant
/// is switched to each tenant in turn (the module services work on the active tenant) and put back at the end. The run is idempotent.
/// </summary>
/// <param name="scopes">The service scope factory (each tenant runs in its own scope and database context).</param>
/// <param name="currentTenant">The desktop session tenant.</param>
public sealed class LegacyLedgerUpgrade(IServiceScopeFactory scopes, ICurrentTenantService currentTenant)
{
    /// <summary>
    /// Migrates the legacy ledger rows of all the tenants: the database is migrated first, then each tenant is run through the
    /// <see cref="LegacyLedgerMigrator"/>.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome of each tenant that has legacy rows or a chart to take over.</returns>
    public async Task<IReadOnlyDictionary<Guid, LegacyLedgerMigrationResult>> RunAsync(CancellationToken cancellationToken = default)
    {
        var tenants = await ListTenantsAsync(cancellationToken).ConfigureAwait(false);
        var (originalId, originalName, originalCountry, originalCurrency) = (currentTenant.TenantId, currentTenant.TenantName, currentTenant.CountryCode, currentTenant.DefaultCurrency);
        Dictionary<Guid, LegacyLedgerMigrationResult> results = [];

        try
        {
            foreach (var (id, name, country, currency) in tenants)
            {
                currentTenant.SetCurrentTenant(id, name, country, currency);
                var scope = scopes.CreateAsyncScope();
                await using (scope.ConfigureAwait(false))
                {
                    results[id] = await scope.ServiceProvider.GetRequiredService<LegacyLedgerMigrator>().MigrateAsync(cancellationToken).ConfigureAwait(false);
                }
            }
        }
        finally
        {
            currentTenant.SetCurrentTenant(originalId, originalName, originalCountry, originalCurrency);
        }

        return results;
    }

    private async Task<List<(Guid Id, string Name, string Country, string Currency)>> ListTenantsAsync(CancellationToken cancellationToken)
    {
        var scope = scopes.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            var context = scope.ServiceProvider.GetRequiredService<FatturaFacileDbContext>();
            _ = await DatabaseMigrator.MigrateAsync(context, cancellationToken).ConfigureAwait(false);
            var rows = await context.Tenants.AsNoTracking().Where(t => t.DeletedAt == null).Select(t => new { t.Id, t.Name, t.Country, t.DefaultCurrency }).ToListAsync(cancellationToken).ConfigureAwait(false);
            return [.. rows.Select(static t => (t.Id, t.Name, t.Country, t.DefaultCurrency))];
        }
    }
}
