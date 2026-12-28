// <copyright file="KpiSnapshotRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Analytics;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Api.Analytics;

/// <summary>Refreshes the KPI snapshots of every tenant, each in its own scope; one that fails does not stop the others.</summary>
/// <param name="scopes">The scope factory.</param>
/// <param name="logger">The logger.</param>
public sealed partial class KpiSnapshotRunner(IServiceScopeFactory scopes, ILogger<KpiSnapshotRunner> logger)
{
    /// <summary>Processes every tenant.</summary>
    /// <param name="day">The day; yesterday of each company when not given.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The snapshots stored per tenant processed successfully.</returns>
    public async Task<IReadOnlyDictionary<Guid, int>> RunAsync(DateOnly? day, CancellationToken cancellationToken)
    {
        var stored = new Dictionary<Guid, int>();
        foreach (var tenantId in await TenantsAsync(cancellationToken).ConfigureAwait(false))
        {
            if (await ProcessAsync(tenantId, day, cancellationToken).ConfigureAwait(false) is { } count)
            {
                stored[tenantId] = count;
            }
        }

        return stored;
    }

    [LoggerMessage(EventId = 6301, Level = LogLevel.Information, Message = "KPI snapshots of tenant {TenantId}: {Stored} stored")]
    private static partial void LogStored(ILogger logger, Guid tenantId, int stored);

    [LoggerMessage(EventId = 6302, Level = LogLevel.Error, Message = "KPI snapshots of tenant {TenantId} failed")]
    private static partial void LogFailed(ILogger logger, Exception exception, Guid tenantId);

    private async Task<List<Guid>> TenantsAsync(CancellationToken cancellationToken)
    {
        var scope = scopes.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            var provider = scope.ServiceProvider.GetRequiredService<ITenantProvider>();
            using var global = provider.BeginGlobalScope();
            var tenants = await scope.ServiceProvider.GetRequiredService<IRepository<Tenant>>().ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
            return [.. tenants.Select(x => x.Id)];
        }
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "One tenant must not stop the others; the failure is logged.")]
    private async Task<int?> ProcessAsync(Guid tenantId, DateOnly? day, CancellationToken cancellationToken)
    {
        try
        {
            var scope = scopes.CreateAsyncScope();
            await using (scope.ConfigureAwait(false))
            {
                scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(tenantId);
                var count = await scope.ServiceProvider.GetRequiredService<ISender>().Send(new RefreshKpiSnapshotsCommand(day), cancellationToken).ConfigureAwait(false);
                LogStored(logger, tenantId, count);
                return count;
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogFailed(logger, exception, tenantId);
            return null;
        }
    }
}
