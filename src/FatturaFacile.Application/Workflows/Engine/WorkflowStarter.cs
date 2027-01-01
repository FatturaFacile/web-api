// <copyright file="WorkflowStarter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Workflows.Remote;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Engine;

/// <summary>Starts the instance a module asks for; the caller saves.</summary>
/// <param name="instances">The instances.</param>
/// <param name="loader">The run loader.</param>
/// <param name="engine">The engine.</param>
/// <param name="trail">The audit chain.</param>
/// <param name="notifier">The approval links.</param>
/// <param name="tenant">The current tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class WorkflowStarter(
    IRepository<WorkflowInstance> instances,
    WorkflowRunLoader loader,
    WorkflowEngine engine,
    WorkflowAuditTrail trail,
    WorkflowApprovalNotifier notifier,
    ITenantProvider tenant,
    IDateTimeProvider clock)
{
    /// <summary>
    /// Starts an instance on a published definition. A run that cannot go on comes back with its blocked reason: the caller
    /// decides whether that fails the request.
    /// </summary>
    /// <param name="definition">The definition.</param>
    /// <param name="documentId">The document.</param>
    /// <param name="initiatorId">Who asks for the approval.</param>
    /// <param name="context">The condition context.</param>
    /// <param name="attach">Links the document to the instance, before the run can end.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The instance.</returns>
    public Task<WorkflowInstance> StartAsync(
        WorkflowDefinition definition,
        Guid documentId,
        Guid initiatorId,
        JsonObject context,
        Action<Guid> attach,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(attach);
        return StartCoreAsync(definition, documentId, initiatorId, context, attach, cancellationToken);
    }

    private async Task<WorkflowInstance> StartCoreAsync(
        WorkflowDefinition definition,
        Guid documentId,
        Guid initiatorId,
        JsonObject context,
        Action<Guid> attach,
        CancellationToken cancellationToken)
    {
        var instance = new WorkflowInstance
        {
            WorkflowDefinitionId = definition.Id,
            WorkflowDefinitionVersion = definition.Version,
            ApprovableType = definition.TargetEntityType,
            ApprovableId = documentId,
            InitiatorUserId = initiatorId,
            ContextSnapshotJson = context.ToJsonString(),
            StartedAt = clock.UtcNow,
        };
        instance.EnsureIdentity();
        instance.AssignTenant(tenant.TenantId);
        var run = await loader.LoadAsync(instance, cancellationToken).ConfigureAwait(false);
        await instances.AddAsync(instance, cancellationToken).ConfigureAwait(false);
        await trail.RecordAsync(
            instance,
            WorkflowAuditEvents.Started,
            initiatorId,
            stepId: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["workflow"] = definition.Code, ["version"] = definition.Version },
            cancellationToken).ConfigureAwait(false);
        attach(instance.Id);
        await engine.StartAsync(run, cancellationToken).ConfigureAwait(false);
        await notifier.NotifyAsync(instance, run.Added, cancellationToken).ConfigureAwait(false);
        await engine.SaveStepsAsync(run, cancellationToken).ConfigureAwait(false);
        return instance;
    }
}
