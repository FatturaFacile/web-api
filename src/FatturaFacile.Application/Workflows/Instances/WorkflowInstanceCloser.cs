// <copyright file="WorkflowInstanceCloser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Workflows.Engine;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Closes a pending instance on request.</summary>
/// <param name="instances">The instances.</param>
/// <param name="loader">The run loader.</param>
/// <param name="engine">The engine.</param>
/// <param name="caller">The caller.</param>
public sealed class WorkflowInstanceCloser(
    IRepository<WorkflowInstance> instances,
    WorkflowRunLoader loader,
    WorkflowEngine engine,
    WorkflowCaller caller)
{
    /// <summary>The instance, or a 404.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    /// <exception cref="EntityNotFoundException">The request is refused.</exception>
    public async Task<WorkflowInstance> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await instances.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw WorkflowErrors.InstanceNotFound();

    /// <summary>Cancels the instance and its open steps.</summary>
    /// <param name="instance">The instance.</param>
    /// <param name="eventType">The event type.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    /// <exception cref="ConflictException">The request is refused.</exception>
    public Task<WorkflowInstanceActionDto> CloseAsync(WorkflowInstance instance, string eventType, string? reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(instance);
        return string.Equals(instance.Status, WorkflowInstanceStatuses.Pending, StringComparison.Ordinal)
            ? CloseCoreAsync(instance, eventType, reason, cancellationToken)
            : throw WorkflowErrors.InstanceClosed();
    }

    private async Task<WorkflowInstanceActionDto> CloseCoreAsync(
        WorkflowInstance instance,
        string eventType,
        string? reason,
        CancellationToken cancellationToken)
    {
        var run = await loader.LoadAsync(instance, cancellationToken).ConfigureAwait(false);
        instance.ClosingReason = reason;
        await engine.CloseAsync(run, WorkflowInstanceStatuses.Cancelled, eventType, caller.UserId, cancellationToken).ConfigureAwait(false);
        await engine.SaveStepsAsync(run, cancellationToken).ConfigureAwait(false);
        return new WorkflowInstanceActionDto(Success: true, instance.Id, instance.Status);
    }
}
