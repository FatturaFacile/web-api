// <copyright file="CmmsScheduleRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Cmms.Schedules;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Api.Cmms;

/// <summary>Runs the CMMS evaluations of every tenant, each in its own scope; one that fails does not stop the others.</summary>
/// <param name="scopes">The scope factory.</param>
/// <param name="logger">The logger.</param>
public sealed partial class CmmsScheduleRunner(IServiceScopeFactory scopes, ILogger<CmmsScheduleRunner> logger)
{
    /// <summary>Processes every tenant.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The summaries of the tenants processed successfully.</returns>
    public async Task<IReadOnlyDictionary<Guid, CmmsScheduleSummaryDto>> RunAsync(CancellationToken cancellationToken)
    {
        var summaries = new Dictionary<Guid, CmmsScheduleSummaryDto>();
        foreach (var tenantId in await TenantsAsync(cancellationToken).ConfigureAwait(false))
        {
            var summary = await ProcessAsync(tenantId, cancellationToken).ConfigureAwait(false);
            if (summary is not null)
            {
                summaries[tenantId] = summary;
            }
        }

        return summaries;
    }

    [LoggerMessage(EventId = 6201, Level = LogLevel.Information, Message = "CMMS evaluations of tenant {TenantId}: {WorkOrders} work orders, {Reorders} reorder requests")]
    private static partial void LogProcessed(ILogger logger, Guid tenantId, int workOrders, int reorders);

    [LoggerMessage(EventId = 6202, Level = LogLevel.Error, Message = "CMMS evaluations of tenant {TenantId} failed")]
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
    private async Task<CmmsScheduleSummaryDto?> ProcessAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        try
        {
            var scope = scopes.CreateAsyncScope();
            await using (scope.ConfigureAwait(false))
            {
                scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(tenantId);
                var summary = await scope.ServiceProvider.GetRequiredService<ISender>().Send(new ProcessCmmsSchedulesCommand(), cancellationToken).ConfigureAwait(false);
                LogProcessed(logger, tenantId, summary.WorkOrders, summary.Reorders);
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
