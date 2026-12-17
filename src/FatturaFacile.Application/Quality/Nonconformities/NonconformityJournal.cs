// <copyright file="NonconformityJournal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>The activity timeline of the non-conformities and their domain events on the audit ledger.</summary>
/// <param name="records">The non-conformities.</param>
/// <param name="events">The timeline entries.</param>
/// <param name="ledger">The audit ledger.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="mapper">The mapper.</param>
public sealed class NonconformityJournal(
    IRepository<QualityNonconformity> records,
    IRepository<QualityNonconformityEvent> events,
    IAuditLedger ledger,
    ICurrentUserService currentUser,
    IMapper mapper)
{
    private const string LedgerModuleCode = "MODULE_40_QUALITY";

    /// <summary>The last sequence written per non-conformity: entries of this unit of work are not counted by the database yet.</summary>
    private readonly Dictionary<Guid, int> _sequences = [];

    /// <summary>Lists the timeline of a non-conformity.</summary>
    /// <param name="id">The non-conformity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entries, oldest first.</returns>
    public async Task<IReadOnlyList<NonconformityEventDto>> TimelineAsync(Guid id, CancellationToken cancellationToken)
    {
        var found = await events.ListAsync(e => e.NonconformityId == id, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(e => e.Sequence).Select(e => mapper.Map<NonconformityEventDto>(e) with { Payload = Parse(e.Payload) })];
    }

    /// <summary>Adds an entry to the timeline.</summary>
    /// <param name="record">The non-conformity.</param>
    /// <param name="name">The event.</param>
    /// <param name="payload">The details, never free text of people.</param>
    /// <param name="from">The status before.</param>
    /// <param name="to">The status after.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task LogAsync(QualityNonconformity record, string name, IReadOnlyDictionary<string, object?>? payload, string? from, string? to, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        return LogCoreAsync(record, name, payload, from, to, cancellationToken);
    }

    /// <summary>Writes a domain event of the module on the audit ledger.</summary>
    /// <param name="action">The action.</param>
    /// <param name="record">The non-conformity.</param>
    /// <param name="details">The details, never free text of people.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AuditAsync(string action, QualityNonconformity record, IReadOnlyDictionary<string, object?> details, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        return ledger.AppendAsync(
            new AppendAuditEntry(LedgerModuleCode, action, "QualityNonconformity", record.Id.ToString("D"), After: details),
            cancellationToken);
    }

    /// <summary>Records an action on another quality record in the audit ledger.</summary>
    /// <param name="action">The ledger action.</param>
    /// <param name="resourceType">The type of the record.</param>
    /// <param name="resourceId">The record.</param>
    /// <param name="details">The details.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AuditAsync(string action, string resourceType, Guid resourceId, IReadOnlyDictionary<string, object?> details, CancellationToken cancellationToken) =>
        ledger.AppendAsync(new AppendAuditEntry(LedgerModuleCode, action, resourceType, resourceId.ToString("D"), After: details), cancellationToken);

    /// <summary>Moves a record to another status, on the timeline and on the ledger.</summary>
    /// <param name="record">The non-conformity.</param>
    /// <param name="to">The new status.</param>
    /// <param name="action">The ledger action.</param>
    /// <param name="notes">The notes kept on the timeline.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task MoveAsync(QualityNonconformity record, string to, string action, string? notes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        return MoveCoreAsync(record, to, action, notes, cancellationToken);
    }

    /// <summary>Moves a non-conformity forward when it is in one of the given statuses, with a timeline entry only.</summary>
    /// <param name="record">The non-conformity.</param>
    /// <param name="to">The new status.</param>
    /// <param name="from">The statuses that move.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AdvanceAsync(QualityNonconformity record, string to, IReadOnlyList<string> from, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        ArgumentNullException.ThrowIfNull(from);
        if (!from.Contains(record.Status, StringComparer.Ordinal))
        {
            return Task.CompletedTask;
        }

        var previous = record.Status;
        record.Status = to;
        records.Update(record);
        return LogCoreAsync(record, "status_changed", payload: null, previous, to, cancellationToken);
    }

    private static JsonElement? Parse(string? payload) => payload is null ? null : JsonSerializer.Deserialize<JsonElement>(payload);

    private async Task LogCoreAsync(QualityNonconformity record, string name, IReadOnlyDictionary<string, object?>? payload, string? from, string? to, CancellationToken cancellationToken)
    {
        if (!_sequences.TryGetValue(record.Id, out var count))
        {
            count = await events.CountAsync(e => e.NonconformityId == record.Id, cancellationToken).ConfigureAwait(false);
        }

        _sequences[record.Id] = count + 1;
        await events.AddAsync(
            new QualityNonconformityEvent
            {
                NonconformityId = record.Id,
                Sequence = count + 1,
                Event = name,
                FromStatus = from,
                ToStatus = to,
                ActorId = currentUser.UserId,
                Payload = payload is { Count: > 0 } ? JsonSerializer.Serialize(payload) : null,
            },
            cancellationToken).ConfigureAwait(false);
    }

    private async Task MoveCoreAsync(QualityNonconformity record, string to, string action, string? notes, CancellationToken cancellationToken)
    {
        var from = record.Status;
        record.Status = to;
        records.Update(record);
        var payload = notes is null ? null : new Dictionary<string, object?>(StringComparer.Ordinal) { ["notes"] = notes };
        await LogCoreAsync(record, "status_changed", payload, from, to, cancellationToken).ConfigureAwait(false);
        await AuditAsync(action, record, new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = from, ["to"] = to }, cancellationToken).ConfigureAwait(false);
    }
}
