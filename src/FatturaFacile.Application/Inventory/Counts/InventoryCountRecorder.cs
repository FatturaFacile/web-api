// <copyright file="InventoryCountRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Records the counts of a session (the legacy "InventoryCountService::recordCount" and "requestRecount"): the difference with the
/// system quantity and its value at the snapshot cost, every round as an entry, and the automatic or supervised recounts.
/// </summary>
/// <param name="lines">The count lines.</param>
/// <param name="entries">The counts recorded on the lines.</param>
/// <param name="policies">The counting policy.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="clock">The clock.</param>
public sealed class InventoryCountRecorder(
    IRepository<InventoryCountLine> lines,
    IRepository<InventoryCountEntry> entries,
    CountPolicyReader policies,
    InventoryCountAudit audit,
    IDateTimeProvider clock)
{
    /// <summary>
    /// The reason of a line sent back by the policy thresholds.
    /// </summary>
    public const string VarianceReason = "variance";

    /// <summary>
    /// The reason of a line sent back by a supervisor.
    /// </summary>
    public const string SupervisorReason = "supervisor";

    /// <summary>
    /// Records a count. A resend with a known client entry id (an offline device syncing again) changes nothing. When the difference
    /// exceeds the recount thresholds of the policy, and the rounds are not used up, the line goes back for a recount.
    /// </summary>
    /// <param name="session">The session.</param>
    /// <param name="record">What the counter found.</param>
    /// <param name="userId">The counter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The line.</returns>
    /// <exception cref="BusinessRuleViolationException">The line is not of the session.</exception>
    public Task<InventoryCountLine> RecordAsync(InventoryCountSession session, CountRecord record, Guid? userId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(record);
        return RecordCoreAsync(session, record, userId, cancellationToken);
    }

    /// <summary>
    /// Sends counted lines back for a second count: the first count is kept and the line is counted again from scratch.
    /// </summary>
    /// <param name="session">The session.</param>
    /// <param name="lineIds">The lines.</param>
    /// <param name="userId">The supervisor.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of lines sent back.</returns>
    /// <exception cref="BusinessRuleViolationException">A line is not of the session or was not counted.</exception>
    public Task<int> RequestRecountAsync(InventoryCountSession session, IReadOnlyCollection<Guid> lineIds, Guid? userId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(lineIds);
        return RequestRecountCoreAsync(session, lineIds, userId, cancellationToken);
    }

    private async Task<InventoryCountLine> RecordCoreAsync(InventoryCountSession session, CountRecord record, Guid? userId, CancellationToken cancellationToken)
    {
        var line = await lines.GetByIdAsync(record.LineId, cancellationToken).ConfigureAwait(false);
        if (line is null || line.InventoryCountSessionId != session.Id)
        {
            throw InventoryCountErrors.ForeignLine();
        }

        if (record.ClientEntryId is { } known && await entries.AnyAsync(e => e.ClientEntryId == known, cancellationToken).ConfigureAwait(false))
        {
            return line;
        }

        var now = clock.UtcNow;
        var counted = InventoryMath.Quantity(record.Quantity);
        var percentage = CountVarianceMath.Percentage(line.SystemQuantity, counted);
        line.RecordCount(counted, percentage, userId, now, record.Notes);
        var entry = new InventoryCountEntry(session.Id, line.Id, line.RecountCount, counted);
        entry.Stamp(userId, now, record.ClientEntryId, record.DeviceId, record.Notes);
        await entries.AddAsync(entry, cancellationToken).ConfigureAwait(false);

        var policy = await policies.CurrentAsync(cancellationToken).ConfigureAwait(false);
        if (line.DiscrepancyQuantity != 0m && CountVarianceMath.RecountDue(policy, line.DiscrepancyValuation, percentage, line.SystemQuantity == 0m, line.RecountCount))
        {
            line.RequestRecount(VarianceReason, now);
            await RecordRecountAsync(session.Id, line, VarianceReason, userId, cancellationToken).ConfigureAwait(false);
        }

        lines.Update(line);
        return line;
    }

    private async Task<int> RequestRecountCoreAsync(InventoryCountSession session, IReadOnlyCollection<Guid> lineIds, Guid? userId, CancellationToken cancellationToken)
    {
        var wanted = lineIds.Distinct().ToArray();
        var found = await lines.ListAsync(l => l.InventoryCountSessionId == session.Id && wanted.Contains(l.Id), cancellationToken).ConfigureAwait(false);
        if (found.Count != wanted.Length)
        {
            throw InventoryCountErrors.ForeignRecountLines();
        }

        var now = clock.UtcNow;
        foreach (var line in found.OrderBy(l => l.Id))
        {
            if (line.CountedQuantity is null)
            {
                throw InventoryCountErrors.UncountedLine();
            }

            line.RequestRecount(SupervisorReason, now);
            lines.Update(line);
            await RecordRecountAsync(session.Id, line, SupervisorReason, userId, cancellationToken).ConfigureAwait(false);
        }

        return found.Count;
    }

    private Task RecordRecountAsync(Guid sessionId, InventoryCountLine line, string reason, Guid? userId, CancellationToken cancellationToken) =>
        audit.RecordAsync(
            sessionId,
            InventoryCountEvent.RecountRequested,
            userId,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["reason"] = reason, ["round"] = line.RecountCount },
            line.Id,
            cancellationToken);
}
