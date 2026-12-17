// <copyright file="BudgetCommitmentLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Writes, takes over and releases the commitments; a requisition never counts twice with its orders.</summary>
/// <param name="commitments">The commitments.</param>
/// <param name="availability">The availability.</param>
/// <param name="guard">The guard.</param>
/// <param name="audit">The audit.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class BudgetCommitmentLedger(
    IRepository<BudgetCommitment> commitments,
    BudgetAvailabilityCalculator availability,
    BudgetSpendGuard guard,
    BudgetAuditTrail audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Writes or updates the commitment of a document; a released one stays released.</summary>
    /// <param name="facts">The document.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task.</returns>
    public Task SyncAsync(CommitmentFacts facts, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(facts);
        return SyncCoreAsync(facts, cancellationToken);
    }

    /// <summary>Releases the commitment of a document.</summary>
    /// <param name="sourceType">The document type.</param>
    /// <param name="sourceId">The document.</param>
    /// <param name="reason">Why.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task.</returns>
    public async Task ReleaseAsync(string sourceType, Guid sourceId, string reason, CancellationToken cancellationToken)
    {
        var found = await FindAsync(sourceType, sourceId, cancellationToken).ConfigureAwait(false);
        if (found is null || string.Equals(found.Status, BudgetCommitmentStatuses.Released, StringComparison.Ordinal))
        {
            return;
        }

        var from = found.Status;
        found.Status = BudgetCommitmentStatuses.Released;
        found.ReleaseReason = reason;
        found.ClosedAt = clock.UtcNow;
        commitments.Update(found);
        await audit.RecordSubjectAsync(
            BudgetAuditSubjects.Commitment,
            found.Id,
            "release",
            new BudgetAuditDetails { FromStatus = from, ToStatus = found.Status, Comment = reason },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <summary>A requisition counts only for what its orders have not taken over.</summary>
    /// <param name="requisitionId">The requisition.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task.</returns>
    public async Task ReconcileRequisitionAsync(Guid requisitionId, CancellationToken cancellationToken)
    {
        var requisition = await FindAsync(BudgetSourceTypes.Requisition, requisitionId, cancellationToken).ConfigureAwait(false);
        if (requisition is null || string.Equals(requisition.Status, BudgetCommitmentStatuses.Released, StringComparison.Ordinal))
        {
            return;
        }

        var orders = await commitments.ListAsync(
            c => c.ParentSourceId == requisitionId && c.SourceType == BudgetSourceTypes.PurchaseOrder && c.Status != BudgetCommitmentStatuses.Released,
            cancellationToken).ConfigureAwait(false);
        requisition.ReleasedAmount = Math.Min(requisition.Amount, orders.Sum(o => o.Amount));
        Close(requisition);
        commitments.Update(requisition);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task<BudgetCommitment?> FindAsync(string sourceType, Guid sourceId, CancellationToken cancellationToken)
    {
        var rows = await commitments.ListAsync(c => c.SourceType == sourceType && c.SourceId == sourceId, cancellationToken).ConfigureAwait(false);
        return rows.Count > 0 ? rows[0] : null;
    }

    private async Task SyncCoreAsync(CommitmentFacts facts, CancellationToken cancellationToken)
    {
        var existing = await FindAsync(facts.SourceType, facts.SourceId, cancellationToken).ConfigureAwait(false);
        if (string.Equals(existing?.Status, BudgetCommitmentStatuses.Released, StringComparison.Ordinal))
        {
            return;
        }

        var version = await availability.GoverningAsync(facts.Date, cancellationToken).ConfigureAwait(false);
        var target = existing ?? new BudgetCommitment { SourceType = facts.SourceType, SourceId = facts.SourceId };
        target.SourceNumber = facts.SourceNumber;
        target.ParentSourceId = facts.ParentSourceId;
        target.CostCenterId = facts.CostCenterId;
        target.ProjectId = facts.ProjectId;
        target.FiscalYear = version?.FiscalYear ?? facts.Date.Year;
        target.Period = version is null ? null : BudgetPeriods.PeriodOfMonth(version, new DateOnly(facts.Date.Year, facts.Date.Month, 1));
        target.CommitmentDate = facts.Date;
        target.Currency = facts.Currency;
        target.Amount = facts.Amount;
        target.ConsumedAmount = Math.Min(facts.Consumed, facts.Amount);
        Close(target);
        if (existing is not null)
        {
            commitments.Update(target);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return;
        }

        await commitments.AddAsync(target, cancellationToken).ConfigureAwait(false);
        await audit.RecordSubjectAsync(
            BudgetAuditSubjects.Commitment,
            target.Id,
            "commit",
            new BudgetAuditDetails
            {
                ToStatus = target.Status,
                Payload = new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["source"] = target.SourceType + ":" + target.SourceNumber,
                    ["amount"] = BudgetNumbers.Amount(target.Amount),
                },
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await guard.SettleAsync(target, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private void Close(BudgetCommitment value)
    {
        var closed = value.Amount <= value.ConsumedAmount + value.ReleasedAmount;
        value.Status = closed ? BudgetCommitmentStatuses.Closed : BudgetCommitmentStatuses.Open;
        value.ClosedAt = closed ? value.ClosedAt ?? clock.UtcNow : null;
    }
}
