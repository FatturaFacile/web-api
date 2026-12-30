// <copyright file="DataExportRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DataExport;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Api.DataExport;

/// <summary>
/// Queues the due schedules, builds the queued exports and removes the expired files of every tenant, each step in its
/// own scope; one that fails does not stop the others.
/// </summary>
/// <param name="scopes">The scope factory.</param>
/// <param name="logger">The logger.</param>
public sealed partial class DataExportRunner(IServiceScopeFactory scopes, ILogger<DataExportRunner> logger)
{
    /// <summary>Processes every tenant.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>How many exports ran.</returns>
    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        var ran = 0;
        foreach (var tenantId in await TenantsAsync(cancellationToken).ConfigureAwait(false))
        {
            var due = await InTenantAsync(tenantId, sender => sender.Send(new ListPendingDataExportsQuery(), cancellationToken)).ConfigureAwait(false);
            foreach (var id in due?.ScheduleIds ?? [])
            {
                _ = await InTenantAsync(tenantId, sender => sender.Send(new RunDueExportScheduleCommand(id), cancellationToken)).ConfigureAwait(false);
            }

            var pending = await InTenantAsync(tenantId, sender => sender.Send(new ListPendingDataExportsQuery(), cancellationToken)).ConfigureAwait(false);
            foreach (var id in pending?.JobIds ?? [])
            {
                if (await InTenantAsync(tenantId, sender => sender.Send(new RunDataExportJobCommand(id), cancellationToken)).ConfigureAwait(false))
                {
                    ran++;
                }
            }

            _ = await InTenantAsync(tenantId, sender => sender.Send(new PurgeDataExportsCommand(), cancellationToken)).ConfigureAwait(false);
        }

        return ran;
    }

    [LoggerMessage(EventId = 6331, Level = LogLevel.Error, Message = "Data exports of tenant {TenantId} failed")]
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

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "One export must not stop the others; the failure is logged.")]
    private async Task<T?> InTenantAsync<T>(Guid tenantId, Func<ISender, Task<T>> send)
    {
        try
        {
            var scope = scopes.CreateAsyncScope();
            await using (scope.ConfigureAwait(false))
            {
                scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(tenantId);
                return await send(scope.ServiceProvider.GetRequiredService<ISender>()).ConfigureAwait(false);
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogFailed(logger, exception, tenantId);
            return default;
        }
    }
}
