// <copyright file="WorkflowClockRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Workflows.Engine;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Api.Workflows;

/// <summary>Applies reminders, escalations and time limits to the pending steps of every tenant; each step has its own scope.</summary>
/// <param name="scopes">The scope factory.</param>
/// <param name="logger">The logger.</param>
public sealed partial class WorkflowClockRunner(IServiceScopeFactory scopes, ILogger<WorkflowClockRunner> logger)
{
    /// <summary>Processes every tenant.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The number of steps that changed.</returns>
    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        var changed = 0;
        foreach (var tenantId in await TenantsAsync(cancellationToken).ConfigureAwait(false))
        {
            foreach (var stepId in await DueAsync(tenantId, cancellationToken).ConfigureAwait(false))
            {
                changed += await ProcessAsync(tenantId, stepId, cancellationToken).ConfigureAwait(false) ? 1 : 0;
            }
        }

        return changed;
    }

    [LoggerMessage(EventId = 6401, Level = LogLevel.Error, Message = "Workflow clock of tenant {TenantId} failed for step {StepId}")]
    private static partial void LogFailed(ILogger logger, Exception exception, Guid tenantId, Guid? stepId);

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
    private async Task<IReadOnlyList<Guid>> DueAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        try
        {
            return await SendAsync(tenantId, new ListDueWorkflowStepsQuery(), cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogFailed(logger, exception, tenantId, stepId: null);
            return [];
        }
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "One step must not stop the others; the failure is logged.")]
    private async Task<bool> ProcessAsync(Guid tenantId, Guid stepId, CancellationToken cancellationToken)
    {
        try
        {
            return await SendAsync(tenantId, new ProcessWorkflowStepClockCommand(stepId), cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogFailed(logger, exception, tenantId, stepId);
            return false;
        }
    }

    private async Task<T> SendAsync<T>(Guid tenantId, IRequest<T> request, CancellationToken cancellationToken)
    {
        var scope = scopes.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(tenantId);
            return await scope.ServiceProvider.GetRequiredService<ISender>().Send(request, cancellationToken).ConfigureAwait(false);
        }
    }
}
