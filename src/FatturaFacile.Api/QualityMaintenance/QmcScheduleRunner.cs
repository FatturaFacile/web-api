// <copyright file="QmcScheduleRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.QualityMaintenance.Schedules;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Api.QualityMaintenance;

/// <summary>Runs the maintenance schedules of every tenant, each in its own scope; one that fails does not stop the others.</summary>
/// <param name="scopes">The scope factory.</param>
/// <param name="logger">The logger.</param>
public sealed partial class QmcScheduleRunner(IServiceScopeFactory scopes, ILogger<QmcScheduleRunner> logger)
{
    /// <summary>Processes every tenant.</summary>
    /// <param name="dryRun">Whether to only report.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The summaries of the tenants processed successfully.</returns>
    public async Task<IReadOnlyDictionary<Guid, QmcScheduleSummaryDto>> RunAsync(bool dryRun, CancellationToken cancellationToken)
    {
        var summaries = new Dictionary<Guid, QmcScheduleSummaryDto>();
        foreach (var tenantId in await TenantsAsync(cancellationToken).ConfigureAwait(false))
        {
            var summary = await ProcessAsync(tenantId, dryRun, cancellationToken).ConfigureAwait(false);
            if (summary is not null)
            {
                summaries[tenantId] = summary;
            }
        }

        return summaries;
    }

    [LoggerMessage(EventId = 6100, Level = LogLevel.Information, Message = "Maintenance schedules of tenant {TenantId}: {PlansDue} plans due, {Created} work orders, {Skipped} skipped, {Failed} failed, {Overdue} calibrations overdue")]
    private static partial void LogProcessed(ILogger logger, Guid tenantId, int plansDue, int created, int skipped, int failed, int overdue);

    [LoggerMessage(EventId = 6101, Level = LogLevel.Error, Message = "Maintenance schedules of tenant {TenantId} failed")]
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
    private async Task<QmcScheduleSummaryDto?> ProcessAsync(Guid tenantId, bool dryRun, CancellationToken cancellationToken)
    {
        try
        {
            var scope = scopes.CreateAsyncScope();
            await using (scope.ConfigureAwait(false))
            {
                scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(tenantId);
                var summary = await scope.ServiceProvider.GetRequiredService<ISender>().Send(new ProcessMaintenanceSchedulesCommand(dryRun), cancellationToken).ConfigureAwait(false);
                LogProcessed(logger, tenantId, summary.PlansDue, summary.WorkOrdersCreated, summary.SkippedOpenWorkOrder, summary.Failed, summary.CalibrationsOverdue);
                return summary;
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogFailed(logger, exception, tenantId);
            return null;
        }
    }
}
