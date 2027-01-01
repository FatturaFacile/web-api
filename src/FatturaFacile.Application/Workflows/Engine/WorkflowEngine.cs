// <copyright file="WorkflowEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Workflows.Calendars;
using FatturaFacile.Application.Workflows.Conditions;
using FatturaFacile.Application.Workflows.Matrices;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Engine;

/// <summary>Moves instances along the published graph.</summary>
/// <param name="resolver">The approver resolver.</param>
/// <param name="matrices">The approval matrices.</param>
/// <param name="trail">The audit chain.</param>
/// <param name="steps">The steps.</param>
/// <param name="clock">The clock.</param>
/// <param name="calendars">The business calendars of the time limits.</param>
/// <param name="tierSources">The matrices of the modules.</param>
/// <param name="outcomes">What happens to the documents of closed instances.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the engine.")]
public sealed class WorkflowEngine(
    WorkflowApproverResolver resolver,
    WorkflowMatrixEvaluator matrices,
    WorkflowAuditTrail trail,
    IRepository<WorkflowInstanceStep> steps,
    IDateTimeProvider clock,
    WorkflowCalendars calendars,
    IEnumerable<IWorkflowTierSource> tierSources,
    WorkflowOutcomeDispatcher outcomes)
{
    private const int MaxHops = 200;

    /// <summary>Runs a new instance from the start node.</summary>
    /// <param name="run">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task StartAsync(WorkflowRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        var start = run.Nodes.Values.First(n => Is(n, WorkflowNodeTypes.Start));
        return EnterAsync(run, start, 0, cancellationToken);
    }

    /// <summary>Settles the node of a step after a vote on it.</summary>
    /// <param name="run">The run.</param>
    /// <param name="step">The step.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task SettleAsync(WorkflowRun run, WorkflowInstanceStep step, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(step);
        return SettleCoreAsync(run, step, cancellationToken);
    }

    /// <summary>
    /// Times a pending step out. The instance takes the "timeout" path of its node when there is one; otherwise the node
    /// is settled with the votes it has once nothing is pending, and expires when they decide nothing.
    /// </summary>
    /// <param name="run">The run.</param>
    /// <param name="step">The step.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task TimeOutAsync(WorkflowRun run, WorkflowInstanceStep step, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(step);
        return TimeOutCoreAsync(run, step, cancellationToken);
    }

    /// <summary>Closes an instance and the steps still open.</summary>
    /// <param name="run">The run.</param>
    /// <param name="status">The status.</param>
    /// <param name="eventType">The event type.</param>
    /// <param name="actorId">The actor id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task CloseAsync(WorkflowRun run, string status, string eventType, Guid? actorId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return CloseCoreAsync(run, status, eventType, actorId, cancellationToken);
    }

    /// <summary>Stores the steps the engine created or changed.</summary>
    /// <param name="run">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task SaveStepsAsync(WorkflowRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return SaveStepsCoreAsync(run, cancellationToken);
    }

    private static Dictionary<string, object?> Data(params (string Key, object? Value)[] values) =>
        values.ToDictionary(v => v.Key, v => v.Value, StringComparer.Ordinal);

    private static bool Is(WorkflowNode node, string type) => string.Equals(node.NodeType, type, StringComparison.Ordinal);

    private static bool Triggers(WorkflowTransition transition, string outcome) =>
        string.Equals(transition.ActionTrigger, outcome, StringComparison.Ordinal);

    private static bool Guarded(WorkflowTransition transition) => !string.Equals(transition.ConditionRulesJson, "[]", StringComparison.Ordinal);

    private static bool Passes(WorkflowRun run, WorkflowTransition transition) =>
        !Guarded(transition) || WorkflowConditions.Holds(WorkflowJson.Element(transition.ConditionRulesJson), run.Context);

    private static WorkflowTransition? Exit(WorkflowRun run, WorkflowNode node, string trigger)
    {
        var exits = run.Outgoing[node.Id].Where(t => Passes(run, t)).ToList();
        return exits.Find(t => Triggers(t, trigger)) ?? exits.Find(t => Triggers(t, WorkflowActionTriggers.Any));
    }

    private static WorkflowTransition? Branch(WorkflowRun run, WorkflowNode node)
    {
        var exits = run.Outgoing[node.Id].ToList();
        var config = WorkflowJson.Element(node.ConfigJson);
        if (config.ValueKind == JsonValueKind.Object && config.TryGetProperty("condition_rules", out var rules))
        {
            return Exit(run, node, WorkflowConditions.Holds(rules, run.Context) ? WorkflowActionTriggers.ConditionTrue : WorkflowActionTriggers.ConditionFalse);
        }

        // The first transition whose rules hold wins; transitions without rules are the fallback.
        return exits.Find(t => Guarded(t) && Passes(run, t))
            ?? exits.Find(t => !Guarded(t) && (Triggers(t, WorkflowActionTriggers.ConditionFalse) || Triggers(t, WorkflowActionTriggers.Any)))
            ?? (exits.Exists(Guarded) ? null : exits.Find(t => !Guarded(t)));
    }

    private static void CancelPending(WorkflowRun run)
    {
        foreach (var step in run.Steps.Where(s => string.Equals(s.Status, WorkflowStepStatuses.Pending, StringComparison.Ordinal)))
        {
            step.Status = WorkflowStepStatuses.Cancelled;
            run.Touch(step);
        }
    }

    private static bool IsMatrix(WorkflowNode node) =>
        string.Equals(node.AssigneeType, WorkflowAssigneeTypes.MatrixLookup, StringComparison.Ordinal)
        || string.Equals(node.AssigneeType, WorkflowAssigneeTypes.MatrixSequential, StringComparison.Ordinal);

    private static bool IsSequentialList(WorkflowNode node) =>
        string.Equals(node.AssigneeType, WorkflowAssigneeTypes.UserListSequential, StringComparison.Ordinal);

    /// <summary>The document attributes for the matrices; the functional amount is never taken from the client.</summary>
    /// <param name="run">The run.</param>
    /// <returns>The attributes.</returns>
    private static JsonElement Attributes(WorkflowRun run)
    {
        var context = JsonNode.Parse(run.Instance.ContextSnapshotJson) as JsonObject ?? [];
        _ = context.Remove("amount_functional");
        return WorkflowJson.Element(context.ToJsonString());
    }

    private static int NextActivation(WorkflowRun run) => run.Steps.Count == 0 ? 1 : run.Steps.Max(s => s.Activation) + 1;

    private static void Skip(WorkflowRun run, IEnumerable<WorkflowInstanceStep> votes)
    {
        foreach (var open in votes.Where(v => string.Equals(v.Status, WorkflowStepStatuses.Pending, StringComparison.Ordinal)))
        {
            open.Status = WorkflowStepStatuses.Skipped;
            run.Touch(open);
        }
    }

    private static int Count(IReadOnlyList<WorkflowInstanceStep> votes, string status) =>
        votes.Count(s => string.Equals(s.Status, status, StringComparison.Ordinal));

    private static bool Joined(WorkflowRun run, WorkflowNode join) =>
        run.Incoming[join.Id]
            .Select(t => run.Nodes[t.FromNodeId])
            .Where(n => Is(n, WorkflowNodeTypes.Approval))
            .All(n =>
            {
                var votes = run.LatestActivation(n.Id);
                return votes.Count > 0
                    && Count(votes, WorkflowStepStatuses.Pending) == 0
                    && Count(votes, WorkflowStepStatuses.Approved) >= WorkflowQuorum.Required(n.ApprovalType, votes.Count);
            });

    private async Task CloseCoreAsync(WorkflowRun run, string status, string eventType, Guid? actorId, CancellationToken cancellationToken)
    {
        CancelPending(run);
        run.Instance.Status = status;
        run.Instance.CompletedAt = clock.UtcNow;
        await trail.RecordAsync(run.Instance, eventType, actorId, stepId: null, Data(("status", status)), cancellationToken).ConfigureAwait(false);
        await outcomes.ApplyAsync(run.Instance, actorId ?? run.ActorId, cancellationToken).ConfigureAwait(false);
    }

    private Task FollowAsync(WorkflowRun run, WorkflowNode node, string trigger, int hops, CancellationToken cancellationToken) =>
        Exit(run, node, trigger) is { } exit
            ? EnterAsync(run, run.Nodes[exit.ToNodeId], hops + 1, cancellationToken)
            : BlockAsync(run, $"No transition leaves the node [{node.NodeKey}] for the outcome [{trigger}].", cancellationToken);

    private async Task EnterAsync(WorkflowRun run, WorkflowNode node, int hops, CancellationToken cancellationToken)
    {
        if (hops > MaxHops)
        {
            await BlockAsync(run, "The graph does not reach an end node.", cancellationToken).ConfigureAwait(false);
            return;
        }

        if (Is(node, WorkflowNodeTypes.ParallelJoin) && !Joined(run, node))
        {
            return;
        }

        run.Instance.CurrentNodeId = node.Id;
        switch (node.NodeType)
        {
            case WorkflowNodeTypes.End:
                var status = run.Rejecting ? WorkflowInstanceStatuses.Rejected : WorkflowInstanceStatuses.Approved;
                await CloseAsync(run, status, run.Rejecting ? WorkflowAuditEvents.Rejected : WorkflowAuditEvents.Approved, actorId: null, cancellationToken)
                    .ConfigureAwait(false);
                break;
            case WorkflowNodeTypes.Start:
                await FollowAsync(run, node, WorkflowActionTriggers.Start, hops, cancellationToken).ConfigureAwait(false);
                break;
            case WorkflowNodeTypes.Approval:
                run.Rejecting = false;
                await AssignAsync(run, node, cancellationToken).ConfigureAwait(false);
                break;
            case WorkflowNodeTypes.Condition:
            case WorkflowNodeTypes.Conditional:
                await (Branch(run, node) is { } branch
                    ? EnterAsync(run, run.Nodes[branch.ToNodeId], hops + 1, cancellationToken)
                    : BlockAsync(run, $"No condition of the node [{node.NodeKey}] holds.", cancellationToken)).ConfigureAwait(false);
                break;
            case WorkflowNodeTypes.ParallelSplit:
                foreach (var exit in run.Outgoing[node.Id])
                {
                    await AssignAsync(run, run.Nodes[exit.ToNodeId], cancellationToken).ConfigureAwait(false);
                }

                break;
            default:
                // Notifications are not sent yet: the run goes straight on.
                var next = run.Outgoing[node.Id].FirstOrDefault(t => Passes(run, t));
                await (next is null
                    ? BlockAsync(run, $"No transition leaves the node [{node.NodeKey}].", cancellationToken)
                    : EnterAsync(run, run.Nodes[next.ToNodeId], hops + 1, cancellationToken)).ConfigureAwait(false);
                break;
        }
    }

    private Task BlockAsync(WorkflowRun run, string reason, CancellationToken cancellationToken)
    {
        run.Instance.BlockedReason = reason.Length > 500 ? reason[..500] : reason;
        run.Instance.BlockedAt = clock.UtcNow;
        return trail.RecordAsync(run.Instance, WorkflowAuditEvents.Blocked, actorId: null, stepId: null, Data(("reason", run.Instance.BlockedReason)), cancellationToken);
    }

    private async Task AssignAsync(WorkflowRun run, WorkflowNode node, CancellationToken cancellationToken)
    {
        if (IsMatrix(node))
        {
            await AssignByMatrixAsync(run, node, cancellationToken).ConfigureAwait(false);
            return;
        }

        var approvers = await resolver.ResolveAsync(node, run.Instance.InitiatorUserId, cancellationToken).ConfigureAwait(false);
        if (approvers.Count == 0)
        {
            await BlockAsync(run, $"Nobody can approve the node [{node.NodeKey}].", cancellationToken).ConfigureAwait(false);
            return;
        }

        var activation = NextActivation(run);
        for (var i = 0; i < (IsSequentialList(node) ? 1 : approvers.Count); i++)
        {
            await CreateStepAsync(run, node, approvers[i], activation, i + 1, pendingTiers: null, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task AssignByMatrixAsync(WorkflowRun run, WorkflowNode node, CancellationToken cancellationToken)
    {
        var source = tierSources.FirstOrDefault(s => s.Handles(run.Instance.ApprovableType, node));
        var result = source is null
            ? await matrices.EvaluateAsync(run.Instance.ApprovableType, Attributes(run), matrixId: null, cancellationToken).ConfigureAwait(false)
            : await source.PlanAsync(run.Instance, cancellationToken).ConfigureAwait(false);
        if (result.AutoApproved)
        {
            await AutoApproveAsync(run, node, cancellationToken).ConfigureAwait(false);
            return;
        }

        if (result.Tiers.Count == 0)
        {
            await BlockAsync(run, $"No approval matrix applies to the node [{node.NodeKey}].", cancellationToken).ConfigureAwait(false);
            return;
        }

        await OpenTiersAsync(run, node, result.Tiers, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Opens the tiers of a matrix: all of them at once, or the lowest level first. The later levels travel with the
    /// steps, so a running approval keeps its approvers when the matrix changes.
    /// </summary>
    /// <param name="run">The run.</param>
    /// <param name="node">The node.</param>
    /// <param name="tiers">The tiers still to open.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    private async Task OpenTiersAsync(WorkflowRun run, WorkflowNode node, IReadOnlyList<WorkflowMatrixTier> tiers, CancellationToken cancellationToken)
    {
        var sequential = string.Equals(node.AssigneeType, WorkflowAssigneeTypes.MatrixSequential, StringComparison.Ordinal);
        var level = tiers.Min(t => t.TierLevel);
        List<WorkflowMatrixTier> later = sequential ? [.. tiers.Where(t => t.TierLevel != level)] : [];
        List<(WorkflowApprover Approver, int Level)> assigned = [];
        foreach (var tier in tiers.Where(t => !sequential || t.TierLevel == level).OrderBy(t => t.TierLevel))
        {
            var approvers = await resolver.ResolveTierAsync(tier, run.Instance.InitiatorUserId, cancellationToken).ConfigureAwait(false);
            if (approvers.Count == 0)
            {
                await BlockAsync(run, $"Nobody can approve a matrix tier of the node [{node.NodeKey}].", cancellationToken).ConfigureAwait(false);
                return;
            }

            assigned.AddRange(approvers.Where(a => !assigned.Exists(x => x.Approver == a)).Select(a => (a, tier.TierLevel)));
        }

        var activation = NextActivation(run);
        var pending = later.Count == 0 ? null : JsonSerializer.Serialize(later);
        foreach (var (approver, tierLevel) in assigned)
        {
            await CreateStepAsync(run, node, approver, activation, tierLevel, pending, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task AutoApproveAsync(WorkflowRun run, WorkflowNode node, CancellationToken cancellationToken)
    {
        var step = new WorkflowInstanceStep
        {
            WorkflowInstanceId = run.Instance.Id,
            WorkflowNodeId = node.Id,
            AssignedRole = "system",
            Status = WorkflowStepStatuses.Approved,
            Activation = NextActivation(run),
            CompletedAt = clock.UtcNow,
        };
        step.AssignTenant(run.Instance.TenantId);
        run.Add(step);
        await trail.RecordAsync(
            run.Instance,
            WorkflowAuditEvents.Decided,
            actorId: null,
            step.Id,
            Data(("node", node.NodeKey), ("decision", WorkflowDecisionTypes.Approved), ("reason", "auto_approve_below")),
            cancellationToken).ConfigureAwait(false);
        await FollowAsync(run, node, WorkflowActionTriggers.Approved, 0, cancellationToken).ConfigureAwait(false);
    }

    private async Task CreateStepAsync(
        WorkflowRun run,
        WorkflowNode node,
        WorkflowApprover approver,
        int activation,
        int tier,
        string? pendingTiers,
        CancellationToken cancellationToken)
    {
        var step = new WorkflowInstanceStep
        {
            WorkflowInstanceId = run.Instance.Id,
            WorkflowNodeId = node.Id,
            AssignedUserId = approver.UserId,
            AssignedRole = approver.Role,
            TierLevel = tier,
            Activation = activation,
            PendingTiersJson = pendingTiers,
            DueAt = await DueAsync(node, cancellationToken).ConfigureAwait(false),
        };
        step.AssignTenant(run.Instance.TenantId);
        run.Add(step);
        await trail.RecordAsync(
            run.Instance,
            WorkflowAuditEvents.Assigned,
            actorId: null,
            step.Id,
            Data(("node", node.NodeKey), ("user_id", approver.UserId), ("role", approver.Role)),
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<DateTime?> DueAsync(WorkflowNode node, CancellationToken cancellationToken)
    {
        if (node.TimeoutHours is not { } hours)
        {
            return null;
        }

        var time = await calendars.ForAsync(node.BusinessCalendarId, cancellationToken).ConfigureAwait(false);
        return time.Add(clock.UtcNow, hours);
    }

    private async Task SettleCoreAsync(WorkflowRun run, WorkflowInstanceStep step, CancellationToken cancellationToken)
    {
        var node = run.Nodes[step.WorkflowNodeId];
        var votes = run.LatestActivation(node.Id);
        bool approved;
        if (IsSequentialList(node))
        {
            approved = string.Equals(step.Status, WorkflowStepStatuses.Approved, StringComparison.Ordinal);
            if (approved)
            {
                var approvers = await resolver.ResolveAsync(node, run.Instance.InitiatorUserId, cancellationToken).ConfigureAwait(false);
                var voted = votes.Select(v => v.AssignedUserId).ToHashSet();
                var next = approvers.FirstOrDefault(a => !voted.Contains(a.UserId));
                if (next is not null)
                {
                    await CreateStepAsync(run, node, next, step.Activation, step.TierLevel + 1, pendingTiers: null, cancellationToken)
                        .ConfigureAwait(false);
                    return;
                }
            }
        }
        else
        {
            var required = WorkflowQuorum.Required(node.ApprovalType, votes.Count);
            var given = Count(votes, WorkflowStepStatuses.Approved);
            approved = given >= required;
            if (!approved && given + Count(votes, WorkflowStepStatuses.Pending) >= required)
            {
                return;
            }
        }

        Skip(run, votes);
        if (approved)
        {
            await ApproveNodeAsync(run, node, step, cancellationToken).ConfigureAwait(false);
            return;
        }

        // A late approver is not a refusal: without one the approval expires.
        if (Count(votes, WorkflowStepStatuses.Rejected) == 0 && Count(votes, WorkflowStepStatuses.TimedOut) > 0)
        {
            await CloseAsync(run, WorkflowInstanceStatuses.Expired, WorkflowAuditEvents.Expired, actorId: null, cancellationToken).ConfigureAwait(false);
            return;
        }

        await RejectNodeAsync(run, node, cancellationToken).ConfigureAwait(false);
    }

    private async Task ApproveNodeAsync(WorkflowRun run, WorkflowNode node, WorkflowInstanceStep step, CancellationToken cancellationToken)
    {
        if (step.PendingTiersJson is { } pending && JsonSerializer.Deserialize<List<WorkflowMatrixTier>>(pending) is { Count: > 0 } tiers)
        {
            await OpenTiersAsync(run, node, tiers, cancellationToken).ConfigureAwait(false);
            return;
        }

        await FollowAsync(run, node, WorkflowActionTriggers.Approved, 0, cancellationToken).ConfigureAwait(false);
    }

    private async Task RejectNodeAsync(WorkflowRun run, WorkflowNode node, CancellationToken cancellationToken)
    {
        // A rejected node ends the other parallel branches as well.
        CancelPending(run);
        run.Rejecting = true;
        if (Exit(run, node, WorkflowActionTriggers.Rejected) is { } exit)
        {
            await EnterAsync(run, run.Nodes[exit.ToNodeId], 1, cancellationToken).ConfigureAwait(false);
            return;
        }

        await CloseAsync(run, WorkflowInstanceStatuses.Rejected, WorkflowAuditEvents.Rejected, actorId: null, cancellationToken).ConfigureAwait(false);
    }

    private async Task TimeOutCoreAsync(WorkflowRun run, WorkflowInstanceStep step, CancellationToken cancellationToken)
    {
        var node = run.Nodes[step.WorkflowNodeId];
        step.Status = WorkflowStepStatuses.TimedOut;
        step.CompletedAt = clock.UtcNow;
        run.Touch(step);
        await trail.RecordAsync(run.Instance, WorkflowAuditEvents.TimedOut, actorId: null, step.Id, Data(("node", node.NodeKey)), cancellationToken)
            .ConfigureAwait(false);
        var votes = run.LatestActivation(node.Id);
        if (Exit(run, node, WorkflowActionTriggers.Timeout) is { } exit)
        {
            Skip(run, votes);
            await EnterAsync(run, run.Nodes[exit.ToNodeId], 1, cancellationToken).ConfigureAwait(false);
            return;
        }

        if (Count(votes, WorkflowStepStatuses.Pending) > 0)
        {
            return;
        }

        if (!IsSequentialList(node) && Count(votes, WorkflowStepStatuses.Approved) >= WorkflowQuorum.Required(node.ApprovalType, votes.Count))
        {
            await ApproveNodeAsync(run, node, step, cancellationToken).ConfigureAwait(false);
            return;
        }

        if (Count(votes, WorkflowStepStatuses.Rejected) > 0)
        {
            await RejectNodeAsync(run, node, cancellationToken).ConfigureAwait(false);
            return;
        }

        await CloseAsync(run, WorkflowInstanceStatuses.Expired, WorkflowAuditEvents.Expired, actorId: null, cancellationToken).ConfigureAwait(false);
    }

    private async Task SaveStepsCoreAsync(WorkflowRun run, CancellationToken cancellationToken)
    {
        foreach (var step in run.Added)
        {
            await steps.AddAsync(step, cancellationToken).ConfigureAwait(false);
        }

        foreach (var step in run.Changed)
        {
            steps.Update(step);
        }
    }
}
