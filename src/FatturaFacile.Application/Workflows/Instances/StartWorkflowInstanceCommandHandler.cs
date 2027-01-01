// <copyright file="StartWorkflowInstanceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Workflows.Engine;
using FatturaFacile.Application.Workflows.Remote;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Starts an instance on the active published version of a definition.</summary>
/// <param name="definitions">The definitions.</param>
/// <param name="instances">The instances.</param>
/// <param name="subjects">The documents.</param>
/// <param name="caller">The caller.</param>
/// <param name="loader">The run loader.</param>
/// <param name="engine">The engine.</param>
/// <param name="trail">The audit chain.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="notifier">The approval links.</param>
public sealed class StartWorkflowInstanceCommandHandler(
    IRepository<WorkflowDefinition> definitions,
    IRepository<WorkflowInstance> instances,
    IWorkflowSubjectDirectory subjects,
    WorkflowCaller caller,
    WorkflowRunLoader loader,
    WorkflowEngine engine,
    WorkflowAuditTrail trail,
    WorkflowInstancePresenter presenter,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    WorkflowApprovalNotifier notifier)
    : IRequestHandler<StartWorkflowInstanceCommand, WorkflowInstanceDto>
{
    /// <inheritdoc/>
    public Task<WorkflowInstanceDto> Handle(StartWorkflowInstanceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <summary>The amount and currency the conditions read come from the document, never from the request.</summary>
    /// <param name="sent">The context of the request.</param>
    /// <param name="facts">The facts of the document.</param>
    /// <returns>The context to keep.</returns>
    private static string Context(string? sent, WorkflowSubjectFacts facts)
    {
        var context = JsonNode.Parse(sent ?? "{}")!.AsObject();
        _ = context.Remove("amount");
        _ = context.Remove("amount_functional");
        _ = context.Remove("currency");
        _ = context.Remove(WorkflowMakers.Property);
        if (facts.Amount is { } amount)
        {
            context["amount"] = amount;
        }

        if (facts.Currency is { } currency)
        {
            context["currency"] = currency;
        }

        return context.ToJsonString();
    }

    private async Task<WorkflowInstanceDto> HandleCoreAsync(StartWorkflowInstanceCommand request, CancellationToken cancellationToken)
    {
        var type = request.ApprovableType.Value!;
        var document = request.ApprovableId.Value!.Value;
        if (!await caller.MayReadSubjectAsync(type, cancellationToken).ConfigureAwait(false))
        {
            throw WorkflowErrors.SubjectForbidden();
        }

        var found = await subjects.LookupAsync(type, [document], cancellationToken).ConfigureAwait(false);
        if (!found.TryGetValue(document, out var facts))
        {
            throw WorkflowErrors.SubjectMissing();
        }

        var code = request.WorkflowCode.Value!.Trim();
        var published = await definitions
            .ListAsync(d => d.Code == code && d.IsActive && d.Status == WorkflowDefinitionStatuses.Published, cancellationToken)
            .ConfigureAwait(false);
        var definition = published.OrderByDescending(d => d.Version).FirstOrDefault() ?? throw WorkflowErrors.DefinitionUnavailable();
        if (!string.Equals(definition.TargetEntityType, type, StringComparison.Ordinal))
        {
            throw WorkflowErrors.SubjectMismatch();
        }

        if (await instances
            .AnyAsync(i => i.ApprovableType == type && i.ApprovableId == document && i.Status == WorkflowInstanceStatuses.Pending, cancellationToken)
            .ConfigureAwait(false))
        {
            throw WorkflowErrors.AlreadyRunning();
        }

        var instance = new WorkflowInstance
        {
            WorkflowDefinitionId = definition.Id,
            WorkflowDefinitionVersion = definition.Version,
            ApprovableType = type,
            ApprovableId = document,
            InitiatorUserId = caller.UserId,
            ContextSnapshotJson = Context(request.ContextJson.Value, facts),
            StartedAt = clock.UtcNow,
        };
        instance.AssignTenant(caller.TenantId);
        var run = await loader.LoadAsync(instance, cancellationToken).ConfigureAwait(false);
        await instances.AddAsync(instance, cancellationToken).ConfigureAwait(false);
        await trail.RecordAsync(
            instance,
            WorkflowAuditEvents.Started,
            caller.UserId,
            stepId: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["workflow"] = code, ["version"] = definition.Version },
            cancellationToken).ConfigureAwait(false);
        await engine.StartAsync(run, cancellationToken).ConfigureAwait(false);
        if (instance.BlockedReason is { } reason)
        {
            throw WorkflowErrors.CannotStart(reason);
        }

        await notifier.NotifyAsync(instance, run.Added, cancellationToken).ConfigureAwait(false);
        await engine.SaveStepsAsync(run, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.ReadAsync(instance, cancellationToken).ConfigureAwait(false);
    }
}
