// <copyright file="PayableItemPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Draws the supplier open items in the contract of the web client (Laravel "AccountingPayablesPresenter::item"): the client
/// names differ from the domain ones and this class is the only place that translates them.
/// </summary>
/// <param name="events">The audit history of the items.</param>
/// <param name="users">The user directory.</param>
public sealed class PayableItemPresenter(IRepository<PayableOpenItemEvent> events, IUserDirectory users)
{
    private const string XmlInvoice = "xml_invoice";
    private const string QrBill = "qr_bill";
    private const string ManualBill = "manual_bill";
    private const string CreditNote = "credit_note";

    private static readonly string[] HistoryEvents = [PayableOpenItemEvent.Disputed, PayableOpenItemEvent.Blocked, PayableOpenItemEvent.Released];

    /// <summary>
    /// Draws an item without its history (the rows of a list).
    /// </summary>
    /// <param name="row">The item with its figures.</param>
    /// <returns>The item of the client contract.</returns>
    public static PayableItemDto Map(PayableItemRow row)
    {
        ArgumentNullException.ThrowIfNull(row);
        var item = row.Item;
        return new PayableItemDto(
            item.Id,
            item.SupplierId,
            row.SupplierName,
            item.CreditorIban,
            DocumentType(item),
            item.DocumentNumber,
            item.DocumentDate,
            item.DueDate,
            item.Currency,
            item.OriginalAmount,
            item.OpenAmount,
            PayableItemStatuses.ToClient(item.Status),
            item.HoldReason,
            row.PaymentRunId,
            Skonto(row));
    }

    /// <summary>
    /// Draws an item with its dispute and block history (the detail of an item).
    /// </summary>
    /// <param name="row">The item with its figures.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The item of the client contract, with its history.</returns>
    public Task<PayableItemDto> MapWithHistoryAsync(PayableItemRow row, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(row);
        return MapWithHistoryCoreAsync(row, cancellationToken);
    }

    private static string HistoryKind(string eventName) => eventName switch
    {
        PayableOpenItemEvent.Disputed => "dispute",
        PayableOpenItemEvent.Blocked => "block",
        _ => "release",
    };

    private static string DocumentType(PayableOpenItem item)
    {
        var byOrigin = item.Source switch
        {
            PayableSources.SwissQr => QrBill,
            PayableSources.Manual => ManualBill,
            _ => XmlInvoice,
        };
        return item.IsCreditNote ? CreditNote : byOrigin;
    }

    private static PayableSkontoDto? Skonto(PayableItemRow row)
    {
        var figures = row.Skonto;
        if (row.Item.IsCreditNote || figures.Percentage is not { } percentage || figures.DeadlineDate is not { } deadline)
        {
            return null;
        }

        var savings = PayableMoney.Round(row.Item.OpenAmount * percentage / 100m);
        var days = deadline.DayNumber - row.Item.DocumentDate.DayNumber;
        var shown = percentage.ToString("0.##", CultureInfo.InvariantCulture);
        var terms = figures.NetDays is { } netDays
            ? string.Create(CultureInfo.InvariantCulture, $"{netDays} days, {shown}% within {days} days")
            : string.Create(CultureInfo.InvariantCulture, $"{shown}% within {days} days");
        return new PayableSkontoDto(
            percentage,
            deadline,
            figures.DaysRemaining ?? 0,
            savings,
            PayableMoney.Round(row.Item.OpenAmount - savings),
            terms);
    }

    private async Task<PayableItemDto> MapWithHistoryCoreAsync(PayableItemRow row, CancellationToken cancellationToken)
    {
        var itemId = row.Item.Id;
        var history = (await events.ListAsync(e => e.OpenItemId == itemId && HistoryEvents.Contains(e.EventName), cancellationToken).ConfigureAwait(false))
            .OrderBy(e => e.OccurredAt)
            .ThenBy(e => e.Id)
            .ToList();
        var names = new Dictionary<Guid, string?>();
        foreach (var actor in history.Where(e => e.ActorId is not null).Select(e => e.ActorId!.Value).Distinct())
        {
            names[actor] = (await users.FindAsync(actor, cancellationToken).ConfigureAwait(false))?.Name;
        }

        var entries = history.ConvertAll(e => new PayableBlockHistoryDto(
            e.Id,
            HistoryKind(e.EventName),
            e.Reason ?? string.Empty,
            e.ActorId is { } actor ? names.GetValueOrDefault(actor) : null,
            PayableAmounts.Instant(e.OccurredAt)));
        return Map(row) with { BlockHistory = entries };
    }
}
