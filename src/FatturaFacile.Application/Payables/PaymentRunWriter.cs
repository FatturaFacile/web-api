// <copyright file="PaymentRunWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Creates a draft payment run from a plan and reserves its items (Laravel "PaymentRunService::create" and "store").
/// </summary>
/// <param name="runs">The payment runs.</param>
/// <param name="runItems">The rows of the runs.</param>
/// <param name="transfers">The transfers of the runs.</param>
/// <param name="offsets">The credit note offsets of the runs.</param>
/// <param name="items">The open items.</param>
/// <param name="log">The audit history of the items.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class PaymentRunWriter(
    IRepository<PayablePaymentRun> runs,
    IRepository<PayablePaymentRunItem> runItems,
    IRepository<PayablePaymentRunTransfer> transfers,
    IRepository<PayablePaymentRunOffset> offsets,
    IRepository<PayableOpenItem> items,
    PayableEventLog log,
    ITenantProvider tenants)
{
    private const string NumberAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    /// <summary>
    /// Builds the number of a run: "DP-", the execution date and six random characters.
    /// </summary>
    /// <param name="executionDate">The execution date.</param>
    /// <returns>The number.</returns>
    public static string NewRunNumber(DateOnly executionDate) =>
        "DP-" + executionDate.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + "-" + RandomNumberGenerator.GetString(NumberAlphabet, 6);

    /// <summary>
    /// Serializes the items left out of a run as the JSON array the run keeps.
    /// </summary>
    /// <param name="excluded">The items left out.</param>
    /// <returns>The JSON array; <see langword="null"/> when nothing was left out.</returns>
    public static string? ExcludedJson(IReadOnlyList<PlannedExclusion> excluded)
    {
        ArgumentNullException.ThrowIfNull(excluded);
        return excluded.Count == 0
            ? null
            : JsonSerializer.Serialize(excluded.Select(e => new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["open_item_id"] = e.OpenItemId.ToString("D"),
                ["document_number"] = e.DocumentNumber,
                ["supplier_id"] = e.SupplierId.ToString("D"),
                ["reason"] = e.Reason,
            }));
    }

    /// <summary>
    /// Creates the draft run of a plan and reserves its items; nothing is saved.
    /// </summary>
    /// <param name="criteria">The criteria the plan was drawn with.</param>
    /// <param name="plan">The plan.</param>
    /// <param name="actorId">Who prepares the run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked run.</returns>
    public Task<PayablePaymentRun> CreateAsync(PayableBatchCriteria criteria, PaymentRunPlan plan, Guid? actorId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(criteria);
        ArgumentNullException.ThrowIfNull(plan);
        return CreateCoreAsync(criteria, plan, actorId, cancellationToken);
    }

    /// <summary>
    /// Saves a plan in a run and reserves its items; nothing is saved to the database (Laravel "PaymentRunService::store").
    /// </summary>
    /// <param name="run">The tracked run.</param>
    /// <param name="plan">The plan.</param>
    /// <param name="actorId">Who prepares the run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the rows are tracked.</returns>
    public Task StoreAsync(PayablePaymentRun run, PaymentRunPlan plan, Guid? actorId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(plan);
        return StoreCoreAsync(run, plan, actorId, cancellationToken);
    }

    private static string Reference(PayablePaymentRun run, PlannedTransfer transfer)
    {
        var reference = run.RunNumber + " " + string.Join(", ", transfer.DocumentNumbers);
        return reference.Length > PayablePaymentRunTransfer.ReferenceMaxLength ? reference[..PayablePaymentRunTransfer.ReferenceMaxLength] : reference;
    }

    private async Task StoreCoreAsync(PayablePaymentRun run, PaymentRunPlan plan, Guid? actorId, CancellationToken cancellationToken)
    {
        var transferIds = new Dictionary<Guid, Guid>();
        foreach (var planned in plan.Transfers)
        {
            var transfer = new PayablePaymentRunTransfer(run.Id, planned.SupplierId, planned.Currency);
            transfer.AssignTenant(run.TenantId);
            transfer.Apply(planned, Reference(run, planned));
            await transfers.AddAsync(transfer, cancellationToken).ConfigureAwait(false);
            foreach (var itemId in planned.ItemIds)
            {
                transferIds[itemId] = transfer.Id;
            }
        }

        foreach (var row in plan.Items)
        {
            var entry = new PayablePaymentRunItem(run.Id, row.OpenItemId, row.SupplierId, row.Kind, row.SelectionReason);
            entry.AssignTenant(run.TenantId);
            entry.Apply(row, transferIds.TryGetValue(row.OpenItemId, out var transferId) ? transferId : null);
            await runItems.AddAsync(entry, cancellationToken).ConfigureAwait(false);
            await ReserveAsync(run, row, actorId, cancellationToken).ConfigureAwait(false);
        }

        foreach (var planned in plan.Offsets)
        {
            var offset = new PayablePaymentRunOffset(run.Id, planned.DebitItemId, planned.CreditItemId, planned.Amount);
            offset.AssignTenant(run.TenantId);
            await offsets.AddAsync(offset, cancellationToken).ConfigureAwait(false);
        }

        run.ApplyTotals(plan.Totals, ExcludedJson(plan.Excluded));
    }

    private async Task ReserveAsync(PayablePaymentRun run, PlannedItem row, Guid? actorId, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(row.OpenItemId, cancellationToken).ConfigureAwait(false)
            ?? throw PayableErrors.ItemNotFound();
        item.MoveTo(PayableItemStatuses.InProposal);
        var context = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["payment_run_id"] = run.Id,
            ["run_number"] = run.RunNumber,
            ["selection_reason"] = row.SelectionReason,
        };
        await log.RecordAsync(item, PayableOpenItemEvent.Proposed, PayableItemStatuses.Open, PayableItemStatuses.InProposal, reason: null, actorId, context, cancellationToken).ConfigureAwait(false);
    }

    private async Task<PayablePaymentRun> CreateCoreAsync(PayableBatchCriteria criteria, PaymentRunPlan plan, Guid? actorId, CancellationToken cancellationToken)
    {
        var run = new PayablePaymentRun(NewRunNumber(criteria.ExecutionDate), criteria.Currency, criteria.CutoffDate, criteria.ExecutionDate);
        run.AssignTenant(tenants.TenantId);
        run.Configure(
            criteria.IncludeSkonto,
            criteria.NetCreditNotes,
            criteria.SupplierIds is null ? null : JsonSerializer.Serialize(criteria.SupplierIds),
            criteria.BankAccountId,
            criteria.Notes);
        await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        await StoreCoreAsync(run, plan, actorId, cancellationToken).ConfigureAwait(false);
        return run;
    }
}
