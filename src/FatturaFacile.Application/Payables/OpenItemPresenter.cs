// <copyright file="OpenItemPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Draws the supplier open items in the contract of the "accounts-payable" API (Laravel "OpenItemResource"), with the reason an
/// item cannot be put in a payment run ("OpenItemService::paymentBlock").
/// </summary>
/// <param name="invoices">The received documents, whose approval state can block a payment.</param>
public sealed class OpenItemPresenter(IRepository<PassiveInvoice> invoices)
{
    /// <summary>
    /// Draws an entry of the audit history.
    /// </summary>
    /// <param name="entry">The entry.</param>
    /// <returns>The entry of the contract.</returns>
    public static OpenItemEventDto MapEvent(PayableOpenItemEvent entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        JsonElement? context = null;
        if (!string.IsNullOrEmpty(entry.Context))
        {
            using var document = JsonDocument.Parse(entry.Context);
            context = document.RootElement.Clone();
        }

        return new OpenItemEventDto(
            entry.Id,
            entry.EventName,
            entry.FromStatus,
            entry.ToStatus,
            entry.Reason,
            entry.ActorId,
            context,
            PayableAmounts.Instant(entry.OccurredAt));
    }

    /// <summary>
    /// Why an item cannot be put in a payment run right now.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <param name="invoiceNotApproved">Whether the received document of the item is blocked by its approval workflow.</param>
    /// <returns>The reason; <see langword="null"/> when the item can be paid.</returns>
    public static string? PaymentBlock(PayableOpenItem item, bool invoiceNotApproved)
    {
        ArgumentNullException.ThrowIfNull(item);
        return item.Status switch
        {
            PayableItemStatuses.Disputed => "disputed",
            PayableItemStatuses.Blocked => "administrative_block",
            _ when string.Equals(item.Status, PayableItemStatuses.Paid, StringComparison.Ordinal) || !item.HasOpenBalance => "settled",
            _ when !string.Equals(item.Status, PayableItemStatuses.Open, StringComparison.Ordinal) => "in_payment_run",
            _ when invoiceNotApproved => "invoice_not_approved",
            _ => null,
        };
    }

    /// <summary>
    /// Draws one item whose approval state is known.
    /// </summary>
    /// <param name="row">The item with its figures.</param>
    /// <param name="today">The current day of the tenant.</param>
    /// <param name="invoiceNotApproved">Whether the received document of the item is blocked by its approval workflow.</param>
    /// <returns>The item of the contract.</returns>
    public static OpenItemDto Map(PayableItemRow row, DateOnly today, bool invoiceNotApproved)
    {
        ArgumentNullException.ThrowIfNull(row);
        var item = row.Item;
        var skonto = row.Skonto;
        return new OpenItemDto(
            item.Id,
            item.SupplierId,
            string.IsNullOrEmpty(row.SupplierName) ? null : row.SupplierName,
            item.PassiveInvoiceId,
            item.Source,
            item.Kind,
            item.DocumentNumber,
            item.DocumentDate,
            item.DueDate,
            item.Currency,
            PayableAmounts.Text(item.OriginalAmount),
            PayableAmounts.Text(item.PaidAmount),
            PayableAmounts.Text(item.DiscountTakenAmount),
            PayableAmounts.Text(item.OpenAmount),
            item.CreditorIban,
            item.Status,
            Hold(item),
            PaymentBlock(item, invoiceNotApproved),
            row.PaymentRunId,
            Math.Max(0, item.DaysPastDue(today)),
            item.Notes,
            skonto.Eligible,
            skonto.Percentage is { } percentage ? PayableAmounts.Text(percentage) : null,
            skonto.DeadlineDate,
            skonto.DaysRemaining,
            PayableAmounts.Text(skonto.SavingsAmount),
            PayableAmounts.Text(skonto.NetPayableWithSkonto),
            PayableAmounts.Text(skonto.StandardAmount),
            skonto.TermsSource,
            skonto.NetDays,
            item.CreatedAt is { } created ? PayableAmounts.Instant(created) : null,
            item.UpdatedAt is { } updated ? PayableAmounts.Instant(updated) : null);
    }

    /// <summary>
    /// Draws a set of items.
    /// </summary>
    /// <param name="rows">The items with their figures.</param>
    /// <param name="today">The current day of the tenant, from which the days past due are counted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The items of the contract, in the order of the rows.</returns>
    public Task<IReadOnlyList<OpenItemDto>> MapAsync(IReadOnlyList<PayableItemRow> rows, DateOnly today, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return MapCoreAsync(rows, today, cancellationToken);
    }

    /// <summary>
    /// Draws one item.
    /// </summary>
    /// <param name="row">The item with its figures.</param>
    /// <param name="today">The current day of the tenant, from which the days past due are counted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The item of the contract.</returns>
    public async Task<OpenItemDto> MapOneAsync(PayableItemRow row, DateOnly today, CancellationToken cancellationToken)
    {
        var mapped = await MapAsync([row], today, cancellationToken).ConfigureAwait(false);
        return mapped[0];
    }

    private static OpenItemHoldDto? Hold(PayableOpenItem item)
    {
        if (!item.IsHeld)
        {
            return null;
        }

        var type = string.Equals(item.Status, PayableItemStatuses.Disputed, StringComparison.Ordinal) ? "dispute" : "administrative_block";
        var heldAt = item.HeldAt is { } moment ? PayableAmounts.Instant(moment) : null;
        return new OpenItemHoldDto(type, item.HoldReason, heldAt, item.HeldBy);
    }

    private async Task<IReadOnlyList<OpenItemDto>> MapCoreAsync(IReadOnlyList<PayableItemRow> rows, DateOnly today, CancellationToken cancellationToken)
    {
        var documentIds = rows.Select(r => r.Item.PassiveInvoiceId).OfType<Guid>().Distinct().ToList();
        var blocked = documentIds.Count == 0
            ? []
            : (await invoices.ListAsync(i => documentIds.Contains(i.Id), cancellationToken).ConfigureAwait(false))
                .Where(i => i.IsPaymentBlocked)
                .Select(i => i.Id)
                .ToHashSet();
        return [.. rows.Select(row => Map(row, today, row.Item.PassiveInvoiceId is { } id && blocked.Contains(id)))];
    }
}
