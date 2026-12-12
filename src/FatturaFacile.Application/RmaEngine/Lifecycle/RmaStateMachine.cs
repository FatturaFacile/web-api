// <copyright file="RmaStateMachine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.RmaEngine.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.RmaEngine;

namespace FatturaFacile.Application.RmaEngine.Lifecycle;

/// <summary>
/// Enforces the lifecycle of a return (Laravel "RmaStateMachine"): it checks the move, stamps the matching timestamp, appends the
/// status history and records the document event. It runs inside the unit of work of the command that triggers the move.
/// </summary>
/// <param name="rmas">The RMA authorisations.</param>
/// <param name="history">The status history.</param>
/// <param name="clock">The clock.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="events">The document events.</param>
public sealed class RmaStateMachine(
    IRepository<RmaAuthorization> rmas,
    IRepository<RmaStatusHistoryEntry> history,
    IDateTimeProvider clock,
    ITenantProvider tenants,
    IDocumentEventRecorder events)
{
    /// <summary>The name of the document type of the events of an RMA of the engine.</summary>
    public const string EventType = "rma_engine";

    /// <summary>
    /// Records the first status of a new return.
    /// </summary>
    /// <param name="rma">The new return.</param>
    /// <param name="actorId">The user who opened it.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the entry is tracked.</returns>
    public Task OpenAsync(RmaAuthorization rma, Guid? actorId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rma);
        return RecordAsync(rma, from: null, RmaEngineStatuses.Requested, actorId, note: null, metadata: null, cancellationToken);
    }

    /// <summary>
    /// Moves a return to another status.
    /// </summary>
    /// <param name="rma">The return.</param>
    /// <param name="target">The target status.</param>
    /// <param name="actorId">The user who moves it.</param>
    /// <param name="metadata">The context of the move.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the move is tracked.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The lifecycle does not allow the move.</exception>
    public Task TransitionAsync(RmaAuthorization rma, string target, Guid? actorId, IReadOnlyDictionary<string, object?>? metadata, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rma);
        ArgumentNullException.ThrowIfNull(target);
        var from = rma.Status;
        Require(from, target);
        rma.MoveTo(target, clock.UtcNow);
        return RecordAsync(rma, from, target, actorId, note: null, metadata, cancellationToken);
    }

    /// <summary>
    /// Refuses a return with its reason.
    /// </summary>
    /// <param name="rma">The return.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="actorId">The user who refuses it.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the move is tracked.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The lifecycle does not allow the move.</exception>
    public Task RejectAsync(RmaAuthorization rma, string reason, Guid? actorId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rma);
        ArgumentNullException.ThrowIfNull(reason);
        var from = rma.Status;
        Require(from, RmaEngineStatuses.Rejected);
        rma.Reject(reason, clock.UtcNow);
        return RecordAsync(rma, from, RmaEngineStatuses.Rejected, actorId, reason, metadata: null, cancellationToken);
    }

    private static void Require(string from, string target)
    {
        if (!RmaEngineStatuses.CanMove(from, target))
        {
            throw RmaEngineErrors.BadTransition(from, target);
        }
    }

    private async Task RecordAsync(RmaAuthorization rma, string? from, string to, Guid? actorId, string? note, IReadOnlyDictionary<string, object?>? metadata, CancellationToken cancellationToken)
    {
        var entry = new RmaStatusHistoryEntry(rma.Id, from, to, actorId, note, metadata is { Count: > 0 } ? JsonSerializer.Serialize(metadata) : null);
        entry.AssignTenant(tenants.TenantId);
        await history.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        if (from is not null)
        {
            rmas.Update(rma);
        }

        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = from, ["to"] = to };
        await events.RecordAsync(EventType, rma.Id, "rma_" + to, payload, cancellationToken).ConfigureAwait(false);
    }
}
