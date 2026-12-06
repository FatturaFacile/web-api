// <copyright file="PaymentRunPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Turns a payment run and its plan into the contracts of the Laravel "PaymentRunResource".
/// </summary>
/// <param name="runItems">The rows of the runs.</param>
/// <param name="transfers">The transfers of the runs.</param>
/// <param name="offsets">The credit note offsets of the runs.</param>
/// <param name="items">The open items.</param>
public sealed class PaymentRunPresenter(
    IRepository<PayablePaymentRunItem> runItems,
    IRepository<PayablePaymentRunTransfer> transfers,
    IRepository<PayablePaymentRunOffset> offsets,
    IRepository<PayableOpenItem> items)
{
    /// <summary>
    /// Maps the plan of a run.
    /// </summary>
    /// <param name="source">The plan.</param>
    /// <returns>The contract of the preview.</returns>
    public static PaymentRunPlanDto Plan(PaymentRunPlan source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new PaymentRunPlanDto(
            [.. source.Items.Select(PlanItem)],
            [.. source.Offsets.Select(Offset)],
            [.. source.Transfers.Select(PlanTransfer)],
            [.. source.Excluded.Select(e => new PaymentRunExcludedDto(e.OpenItemId, e.DocumentNumber, e.SupplierId, e.Reason))],
            Totals(source.Totals.DebitTotal, source.Totals.CreditNettedTotal, source.Totals.SkontoTotal, source.Totals.NetTotal, source.Totals.ItemsCount, source.Totals.TransfersCount));
    }

    /// <summary>
    /// Maps a run for the list: without its rows, transfers and offsets.
    /// </summary>
    /// <param name="run">The run.</param>
    /// <returns>The contract of the run.</returns>
    public static PaymentRunDto ToSummary(PayablePaymentRun run)
    {
        ArgumentNullException.ThrowIfNull(run);
        return Map(run, rows: null, runTransfers: null, runOffsets: null);
    }

    /// <summary>
    /// Maps a run with its rows, transfers and offsets.
    /// </summary>
    /// <param name="run">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contract of the run.</returns>
    public Task<PaymentRunDto> ToDtoAsync(PayablePaymentRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return ToDtoCoreAsync(run, cancellationToken);
    }

    private static PaymentRunTotalsDto Totals(decimal debit, decimal credit, decimal skonto, decimal net, int itemsCount, int transfersCount) =>
        new(PayableAmounts.Text(debit), PayableAmounts.Text(credit), PayableAmounts.Text(skonto), PayableAmounts.Text(net), itemsCount, transfersCount);

    private static string? Text(decimal? amount) => amount is { } value ? PayableAmounts.Text(value) : null;

    private static PaymentRunOffsetDto Offset(PlannedOffset source) => new(source.DebitItemId, source.CreditItemId, PayableAmounts.Text(source.Amount));

    private static PaymentRunOffsetDto Offset(PayablePaymentRunOffset source) => new(source.DebitItemId, source.CreditItemId, PayableAmounts.Text(source.Amount));

    private static PaymentRunPlanItemDto PlanItem(PlannedItem source) => new(
        source.OpenItemId,
        source.SupplierId,
        source.Kind,
        source.DocumentNumber,
        source.DueDate,
        source.SelectionReason,
        PayableAmounts.Text(source.OpenAmount),
        Text(source.SkontoPercentage),
        source.SkontoDeadline,
        PayableAmounts.Text(source.SkontoAmount),
        PayableAmounts.Text(source.CreditAppliedAmount),
        PayableAmounts.Text(source.CashAmount),
        PayableAmounts.Text(source.CreditUsedAmount),
        source.CreditorIban);

    private static PaymentRunPlanTransferDto PlanTransfer(PlannedTransfer source) => new(
        source.SupplierId,
        source.CreditorIban,
        source.Currency,
        PayableAmounts.Text(source.GrossAmount),
        PayableAmounts.Text(source.SkontoAmount),
        PayableAmounts.Text(source.CreditNettedAmount),
        PayableAmounts.Text(source.Amount),
        source.ItemIds.Count,
        source.ItemIds,
        source.DocumentNumbers);

    private static List<PaymentRunExcludedDto> Excluded(string? json)
    {
        var rows = string.IsNullOrWhiteSpace(json) ? null : JsonSerializer.Deserialize<List<Dictionary<string, string>>>(json);
        return [.. (rows ?? []).Select(Excluded)];
    }

    private static PaymentRunExcludedDto Excluded(Dictionary<string, string> source)
    {
        _ = Guid.TryParse(source.GetValueOrDefault("open_item_id"), out var itemId);
        _ = Guid.TryParse(source.GetValueOrDefault("supplier_id"), out var supplierId);
        return new PaymentRunExcludedDto(itemId, source.GetValueOrDefault("document_number") ?? string.Empty, supplierId, source.GetValueOrDefault("reason") ?? string.Empty);
    }

    private static string? Instant(DateTime? moment) => moment is { } value ? PayableAmounts.Instant(value) : null;

    private static PaymentRunWorkflowDto Workflow(PayablePaymentRun run) => new(
        run.CreatedBy,
        run.SubmittedBy,
        Instant(run.SubmittedAt),
        run.ApprovedBy,
        Instant(run.ApprovedAt),
        run.RejectedBy,
        Instant(run.RejectedAt),
        run.RejectionReason,
        run.ExecutedBy,
        Instant(run.ExecutedAt));

    private static PaymentRunDto Map(PayablePaymentRun run, List<PaymentRunItemDto>? rows, List<PaymentRunTransferDto>? runTransfers, List<PaymentRunOffsetDto>? runOffsets) => new(
        run.Id,
        run.RunNumber,
        run.Status,
        run.Currency,
        run.CutoffDate,
        run.ExecutionDate,
        run.BankAccountId,
        run.IncludeSkonto,
        run.NetCreditNotes,
        Totals(run.DebitTotal, run.CreditNettedTotal, run.SkontoTotal, run.NetTotal, run.ItemsCount, run.TransfersCount),
        Excluded(run.Excluded),
        run.Notes,
        Workflow(run),
        rows,
        runTransfers,
        runOffsets,
        Instant(run.CreatedAt));

    private static PaymentRunItemDto Row(PayablePaymentRunItem source, PayableOpenItem? item) => new(
        source.Id,
        source.OpenItemId,
        source.TransferId,
        source.SupplierId,
        item?.DocumentNumber,
        item?.Status,
        source.Kind,
        source.SelectionReason,
        PayableAmounts.Text(source.OpenAmount),
        Text(source.SkontoPercentage),
        source.SkontoDeadline,
        PayableAmounts.Text(source.SkontoAmount),
        PayableAmounts.Text(source.CreditAppliedAmount),
        PayableAmounts.Text(source.CashAmount),
        PayableAmounts.Text(source.CreditUsedAmount));

    private static PaymentRunTransferDto Transfer(PayablePaymentRunTransfer source) => new(
        source.Id,
        source.SupplierId,
        source.CreditorIban,
        source.Currency,
        PayableAmounts.Text(source.GrossAmount),
        PayableAmounts.Text(source.SkontoAmount),
        PayableAmounts.Text(source.CreditNettedAmount),
        PayableAmounts.Text(source.Amount),
        source.ItemsCount,
        source.Reference,
        source.Status);

    private async Task<PaymentRunDto> ToDtoCoreAsync(PayablePaymentRun run, CancellationToken cancellationToken)
    {
        var rows = (await runItems.ListAsync(r => r.PaymentRunId == run.Id, cancellationToken).ConfigureAwait(false)).OrderBy(r => r.Id).ToList();
        var itemIds = rows.Select(r => r.OpenItemId).Distinct().ToList();
        var documents = itemIds.Count == 0
            ? []
            : (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var runTransfers = (await transfers.ListAsync(t => t.PaymentRunId == run.Id, cancellationToken).ConfigureAwait(false)).OrderBy(t => t.Id).ToList();
        var runOffsets = (await offsets.ListAsync(o => o.PaymentRunId == run.Id, cancellationToken).ConfigureAwait(false)).OrderBy(o => o.Id).ToList();
        return Map(
            run,
            [.. rows.Select(r => Row(r, documents.GetValueOrDefault(r.OpenItemId)))],
            [.. runTransfers.Select(Transfer)],
            [.. runOffsets.Select(Offset)]);
    }
}
