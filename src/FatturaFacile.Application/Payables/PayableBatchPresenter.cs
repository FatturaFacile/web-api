// <copyright file="PayableBatchPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Draws the payment runs in the contract of the web client (Laravel "AccountingPayablesPresenter::batch" and "plannedBatch"):
/// the client names differ from the domain ones ("batch" for payment run, "pending_approval" for "pending_cfo_approval") and
/// this class is the only place that translates them.
/// </summary>
/// <param name="runItems">The rows of the runs.</param>
/// <param name="transfers">The transfers of the runs.</param>
/// <param name="offsets">The credit note offsets of the runs.</param>
/// <param name="items">The open items.</param>
/// <param name="names">The supplier names.</param>
/// <param name="users">The user directory.</param>
/// <param name="clock">The clock.</param>
public sealed class PayableBatchPresenter(
    IRepository<PayablePaymentRunItem> runItems,
    IRepository<PayablePaymentRunTransfer> transfers,
    IRepository<PayablePaymentRunOffset> offsets,
    IRepository<PayableOpenItem> items,
    PayableSupplierNames names,
    IUserDirectory users,
    IDateTimeProvider clock)
{
    /// <summary>The identifier of the batch of a preview.</summary>
    public const string PreviewId = "preview";

    /// <summary>
    /// Gets the reason the client shows for an item left out of a proposal.
    /// </summary>
    /// <param name="reason">The reason of the domain.</param>
    /// <returns>"disputed", "in_batch" or "blocked".</returns>
    public static string ExcludedReason(string reason) => reason switch
    {
        "disputed" => "disputed",
        "in_treasury_proposal" or "in_batch" => "in_batch",
        _ => "blocked",
    };

    /// <summary>
    /// Draws a saved payment run.
    /// </summary>
    /// <param name="run">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The batch of the client contract.</returns>
    public Task<PayableBatchDto> ToDtoAsync(PayablePaymentRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return ToDtoCoreAsync(run, cancellationToken);
    }

    /// <summary>
    /// Draws the plan of a run that is not saved (a preview).
    /// </summary>
    /// <param name="plan">The plan.</param>
    /// <param name="cutoffDate">The cutoff date.</param>
    /// <param name="currency">The currency.</param>
    /// <param name="prioritizeSkonto">Whether the cash discount is taken.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The batch of the client contract, with the identifier "preview".</returns>
    public Task<PayableBatchDto> PlannedAsync(PaymentRunPlan plan, DateOnly cutoffDate, string currency, bool prioritizeSkonto, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plan);
        var batchRows = plan.Items.Select(r => new BatchRow(
            r.OpenItemId,
            r.SupplierId,
            r.Kind,
            r.DocumentNumber,
            r.DueDate.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
            r.OpenAmount,
            r.SkontoAmount,
            r.CreditUsedAmount,
            TransferId: null)).ToList();
        var batchTransfers = plan.Transfers.Select(t => new BatchTransfer(
            t.SupplierId,
            t.CreditorIban ?? string.Empty,
            t.Currency,
            t.GrossAmount,
            t.SkontoAmount,
            t.CreditNettedAmount,
            t.Amount,
            t.ItemIds)).ToList();
        var header = new BatchHeader(PreviewId, Number: null, PaymentRunStatuses.Draft, cutoffDate, currency, prioritizeSkonto, ExecutedAt: null, PayableAmounts.Instant(clock.UtcNow));
        return AssembleAsync(header, batchRows, batchTransfers, plan.Offsets, plan.Totals, approval: null, cancellationToken);
    }

    private static PendingApproval? Approval(PayablePaymentRun run)
    {
        return (run.ApprovedBy, run.RejectedBy) switch
        {
            ({ } approver, _) => new PendingApproval(approver, "approved", Reason: null, run.ApprovedAt),
            (_, { } rejecter) => new PendingApproval(rejecter, "rejected", run.RejectionReason, run.RejectedAt),
            _ => null,
        };
    }

    private async Task<PayableBatchDto> AssembleAsync(
        BatchHeader header,
        List<BatchRow> rows,
        List<BatchTransfer> transfers,
        IReadOnlyList<PlannedOffset> offsets,
        PlanTotals totals,
        PendingApproval? approval,
        CancellationToken cancellationToken)
    {
        var suppliers = await names.LoadAsync([.. rows.Select(r => r.SupplierId).Concat(transfers.Select(t => t.SupplierId))], cancellationToken).ConfigureAwait(false);
        string? NameOf(Guid supplierId) => suppliers.TryGetValue(supplierId, out var contact) ? PayableSupplierNames.Of(contact) : null;

        var invoices = rows.Where(r => string.Equals(r.Kind, PayableKinds.Invoice, StringComparison.Ordinal)).ToList();
        PayableBatchLineDto Line(BatchRow r) => new(
            r.OpenItemId,
            r.SupplierId,
            NameOf(r.SupplierId),
            r.DocumentNumber,
            r.DueDate,
            r.OpenAmount,
            PayableMoney.Round(r.OpenAmount - r.SkontoAmount),
            r.SkontoAmount > 0m,
            r.SkontoAmount);

        var groups = transfers.ConvertAll(transfer => new PayableBatchTransferDto(
            transfer.Iban,
            transfer.SupplierId,
            NameOf(transfer.SupplierId),
            transfer.Currency,
            transfer.Gross,
            transfer.CreditNetted,
            transfer.Skonto,
            transfer.Amount,
            [.. invoices.Where(r => transfer.ItemIds.Contains(r.OpenItemId)).Select(Line)]));
        var setOffs = rows.Where(r => string.Equals(r.Kind, PayableKinds.CreditNote, StringComparison.Ordinal))
            .Select(r => new PayableBatchSetOffDto(
                r.OpenItemId,
                r.DocumentNumber,
                r.SupplierId,
                NameOf(r.SupplierId),
                r.CreditUsed,
                [.. offsets.Where(o => o.CreditItemId == r.OpenItemId).Select(o => o.DebitItemId)]))
            .ToList();
        PayableBatchApprovalDto? decision = null;
        if (approval is not null)
        {
            var user = await users.FindAsync(approval.UserId, cancellationToken).ConfigureAwait(false);
            decision = new PayableBatchApprovalDto(user?.Name, approval.Decision, approval.Reason, approval.DecidedAt is { } at ? PayableAmounts.Instant(at) : null);
        }

        return new PayableBatchDto(
            header.Id,
            header.Number,
            header.Status,
            header.CutoffDate,
            header.Currency,
            header.PrioritizeSkonto,
            new PayableBatchTotalsDto(totals.DebitTotal, totals.CreditNettedTotal, totals.SkontoTotal, totals.NetTotal, totals.TransfersCount, invoices.Count),
            groups,
            setOffs,
            decision,
            header.ExecutedAt,
            header.CreatedAt);
    }

    private async Task<PayableBatchDto> ToDtoCoreAsync(PayablePaymentRun run, CancellationToken cancellationToken)
    {
        var runId = run.Id;
        var rows = (await runItems.ListAsync(r => r.PaymentRunId == runId, cancellationToken).ConfigureAwait(false)).OrderBy(r => r.CreatedAt).ThenBy(r => r.Id).ToList();
        var savedTransfers = (await transfers.ListAsync(t => t.PaymentRunId == runId, cancellationToken).ConfigureAwait(false)).OrderBy(t => t.CreatedAt).ThenBy(t => t.Id).ToList();
        var savedOffsets = (await offsets.ListAsync(o => o.PaymentRunId == runId, cancellationToken).ConfigureAwait(false)).OrderBy(o => o.CreatedAt).ThenBy(o => o.Id).ToList();
        var itemIds = rows.ConvertAll(r => r.OpenItemId);
        var documents = itemIds.Count == 0
            ? []
            : (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);

        var batchRows = rows.ConvertAll(r => new BatchRow(
            r.OpenItemId,
            r.SupplierId,
            r.Kind,
            documents.GetValueOrDefault(r.OpenItemId)?.DocumentNumber ?? string.Empty,
            documents.GetValueOrDefault(r.OpenItemId)?.DueDate.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty,
            r.OpenAmount,
            r.SkontoAmount,
            r.CreditUsedAmount,
            r.TransferId));
        var batchTransfers = savedTransfers.ConvertAll(t => new BatchTransfer(
            t.SupplierId,
            t.CreditorIban ?? string.Empty,
            t.Currency,
            t.GrossAmount,
            t.SkontoAmount,
            t.CreditNettedAmount,
            t.Amount,
            [.. rows.Where(r => r.TransferId == t.Id).Select(r => r.OpenItemId)]));
        var batchOffsets = savedOffsets.ConvertAll(o => new PlannedOffset(o.DebitItemId, o.CreditItemId, o.Amount));
        var totals = new PlanTotals(run.DebitTotal, run.CreditNettedTotal, run.SkontoTotal, run.NetTotal, run.ItemsCount, run.TransfersCount);
        var header = new BatchHeader(
            run.Id.ToString("D"),
            run.RunNumber,
            PaymentRunStatuses.ToClient(run.Status),
            run.CutoffDate,
            run.Currency,
            run.IncludeSkonto,
            run.ExecutedAt is { } executed ? PayableAmounts.Instant(executed) : null,
            run.CreatedAt is { } created ? PayableAmounts.Instant(created) : PayableAmounts.Instant(clock.UtcNow));
        return await AssembleAsync(header, batchRows, batchTransfers, batchOffsets, totals, Approval(run), cancellationToken).ConfigureAwait(false);
    }

    private sealed record BatchHeader(string Id, string? Number, string Status, DateOnly CutoffDate, string Currency, bool PrioritizeSkonto, string? ExecutedAt, string CreatedAt);

    private sealed record BatchRow(
        Guid OpenItemId,
        Guid SupplierId,
        string Kind,
        string DocumentNumber,
        string DueDate,
        decimal OpenAmount,
        decimal SkontoAmount,
        decimal CreditUsed,
        Guid? TransferId);

    private sealed record BatchTransfer(
        Guid SupplierId,
        string Iban,
        string Currency,
        decimal Gross,
        decimal Skonto,
        decimal CreditNetted,
        decimal Amount,
        IReadOnlyList<Guid> ItemIds);

    private sealed record PendingApproval(Guid UserId, string Decision, string? Reason, DateTime? DecidedAt);
}
