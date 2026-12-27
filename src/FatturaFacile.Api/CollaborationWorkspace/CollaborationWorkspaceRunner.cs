// <copyright file="CollaborationWorkspaceRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.CollaborationWorkspace;
using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Api.CollaborationWorkspace;

/// <summary>Runs the background work of the collaboration workspace company by company.</summary>
/// <param name="scopes">The scope factory.</param>
/// <param name="logger">The log.</param>
public sealed partial class CollaborationWorkspaceRunner(IServiceScopeFactory scopes, ILogger<CollaborationWorkspaceRunner> logger)
{
    /// <summary>Sends and closes approval cards and, when asked, synchronises the calendars.</summary>
    /// <param name="calendars">Whether the calendars are synchronised too.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task RunAsync(bool calendars, CancellationToken cancellationToken)
    {
        foreach (var tenantId in await TenantsAsync(cancellationToken).ConfigureAwait(false))
        {
            await SendAsync(tenantId, new DispatchApprovalCardsCommand(), cancellationToken).ConfigureAwait(false);
            if (calendars)
            {
                await SendAsync(tenantId, new SyncDueCalendarsCommand(), cancellationToken).ConfigureAwait(false);
            }
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "{Job} failed for tenant {TenantId}")]
    private static partial void LogFailed(ILogger logger, Exception exception, string job, Guid tenantId);

    private async Task<List<Guid>> TenantsAsync(CancellationToken cancellationToken)
    {
        var scope = scopes.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            using var global = scope.ServiceProvider.GetRequiredService<ITenantProvider>().BeginGlobalScope();
            var connected = await scope.ServiceProvider.GetRequiredService<IRepository<WorkspaceIntegration>>()
                .ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
            return [.. connected.Select(i => i.TenantId).OfType<Guid>().Distinct()];
        }
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "One company must not stop the others; the failure is logged.")]
    private async Task SendAsync(Guid tenantId, IRequest<int> request, CancellationToken cancellationToken)
    {
        try
        {
            var scope = scopes.CreateAsyncScope();
            await using (scope.ConfigureAwait(false))
            {
                scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(tenantId);
                _ = await scope.ServiceProvider.GetRequiredService<ISender>().Send(request, cancellationToken).ConfigureAwait(false);
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogFailed(logger, exception, request.GetType().Name, tenantId);
        }
    }
}
