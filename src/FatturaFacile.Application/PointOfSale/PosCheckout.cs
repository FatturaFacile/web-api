// <copyright file="PosCheckout.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FiscalRetail;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>
/// Checks a cart out in one transaction: prices it on the server, applies the running promotions, respects the stock holds, settles the split payments, takes the goods out of the till
/// warehouse, issues the invoice or commercial document asked for and gives the sale the next number of its till. A second call with the same client key
/// returns the stored order untouched.
/// </summary>
/// <param name="orders">The orders.</param>
/// <param name="lines">The order lines.</param>
/// <param name="payments">The payment lines.</param>
/// <param name="builder">The cart preparation.</param>
/// <param name="tenders">The tender checks.</param>
/// <param name="stock">The stock issue.</param>
/// <param name="invoicing">The invoicing.</param>
/// <param name="fiscalDocuments">The commercial documents.</param>
/// <param name="transmitter">The transmission of commercial documents.</param>
/// <param name="feed">The channel feed.</param>
/// <param name="promotions">The promotions of the till.</param>
/// <param name="holds">The stock holds of the channels.</param>
/// <param name="problems">The problem texts.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the one checkout, injected.")]
public sealed class PosCheckout(
    IRepository<PosOrder> orders,
    IRepository<PosOrderLine> lines,
    IRepository<PosPaymentLine> payments,
    PosOrderBuilder builder,
    PosTenderCheck tenders,
    PosStockIssuer stock,
    PosInvoicing invoicing,
    CommercialDocumentIssuer fiscalDocuments,
    CorrispettiviTransmitter transmitter,
    RetailChannelFeed feed,
    RetailSalePromotions promotions,
    RetailHoldGuard holds,
    PosProblemText problems,
    PosOrderPresenter presenter,
    ITenantCalendar calendar,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Checks a cart out.</summary>
    /// <param name="input">The cart.</param>
    /// <param name="fromSync">Whether the sale was already made offline: problems that would lose it are reported instead.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order.</returns>
    public Task<PosOrderResult> CompleteAsync(PosOrderInput input, bool fromSync, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return CompleteCoreAsync(input, fromSync, cancellationToken);
    }

    private async Task<PosOrderResult> CompleteCoreAsync(PosOrderInput input, bool fromSync, CancellationToken cancellationToken)
    {
        var key = input.ClientOfflineUuid!.Value;
        if (await StoredAsync(key, cancellationToken).ConfigureAwait(false) is { } stored)
        {
            return stored;
        }

        try
        {
            var attempt = await AttemptAsync(input, fromSync, invoiceProblem: null, cancellationToken).ConfigureAwait(false);
            if (attempt.InvoiceProblem is { } problem)
            {
                // The sale was made: keep it as a receipt and report the document the manager has to issue.
                unitOfWork.DiscardChanges();
                attempt = await AttemptAsync(input, fromSync, problem, cancellationToken).ConfigureAwait(false);
            }

            // Sent only once the sale is committed: the channel is never called while the numbering and the day are locked.
            if (attempt.Result!.Order.CommercialDocumentId is { } issued)
            {
                await transmitter.TransmitDocumentAsync(issued, cancellationToken).ConfigureAwait(false);
            }

            await feed.SaleCompletedAsync(attempt.Result.Order, cancellationToken).ConfigureAwait(false);

            return attempt.Result;
        }
        catch (Exception exception) when (exception is UniqueConstraintViolationException or ConflictException)
        {
            // The same cart may have arrived twice at the same time: the other request stored it.
            unitOfWork.DiscardChanges();
            return await StoredAsync(key, cancellationToken).ConfigureAwait(false)
                ?? throw new ConflictException("concurrent_update", "The record was changed by someone else. Reload it and try again.");
        }
    }

    private async Task<PosOrderResult?> StoredAsync(Guid key, CancellationToken cancellationToken)
    {
        var found = (await orders.ListAsync(o => o.ClientOfflineUuid == key, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return found is null || !PosOrderStatuses.IsSettled(found.Status)
            ? null
            : new PosOrderResult(await presenter.PresentAsync(found, cancellationToken).ConfigureAwait(false), Created: false);
    }

    private async Task<PosCheckoutAttempt> AttemptAsync(PosOrderInput input, bool fromSync, DomainException? invoiceProblem, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        var key = input.ClientOfflineUuid!.Value;
        var parked = (await orders.ListAsync(o => o.ClientOfflineUuid == key, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var order = parked is null ? new PosOrder { ClientOfflineUuid = key } : (await orders.GetByIdAsync(parked.Id, cancellationToken).ConfigureAwait(false))!;
        var documentType = input.DocumentType ?? PosDocumentTypes.Receipt;
        var draft = await builder.BuildAsync(input, parked?.PosSessionId ?? input.PosSessionId!.Value, documentType, cancellationToken).ConfigureAwait(false);
        PosInvoicing.EnsureCustomerFits(documentType, draft.Customer);

        // A sale synced by the POS terminal was already charged at the price of the till: nothing is discounted afterwards.
        var applied = fromSync ? [] : await promotions.ApplyAsync(draft.Lines, input.IssuedAt, cancellationToken).ConfigureAwait(false);
        var held = draft.Terminal.WarehouseId is { } shelf
            ? await holds.CheckAsync(shelf, draft.Lines, cancellationToken).ConfigureAwait(false)
            : [];
        if (held.Count > 0 && !fromSync && !input.MadeOffline)
        {
            throw new BusinessRuleViolationException(
                RetailHoldGuard.Code,
                held[0].Message,
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["product_id"] = held[0].ProductId });
        }

        var verified = await tenders.CheckAsync(input.Payments ?? [], draft, fromSync, order.Id, cancellationToken).ConfigureAwait(false);
        var roundCash = string.Equals(PosTerminalSettings.Of(draft.Terminal).Rounding.Mode, "chf_005", StringComparison.Ordinal);
        var settlement = PosTenderSettlement.Settle(draft.TotalGross, roundCash, verified.Payments);
        var sequence = draft.Terminal.LastOrderNumber + 1;
        var number = string.Create(CultureInfo.InvariantCulture, $"{draft.Terminal.TerminalCode}-{sequence:D6}");

        var conflicts = new List<PosConflictDto>(verified.Conflicts);
        conflicts.AddRange(held);
        if (draft.Terminal.WarehouseId is { } warehouse)
        {
            conflicts.AddRange(await stock.IssueAsync(order.Id, number, warehouse, draft.Customer?.Id, draft.Lines, cancellationToken).ConfigureAwait(false));
        }

        Guid? invoiceId = null;
        Guid? commercialDocumentId = null;
        if (invoiceProblem is not null)
        {
            conflicts.Add(await problems.ConflictAsync(invoiceProblem, cancellationToken).ConfigureAwait(false));
        }
        else if (PosDocumentTypes.JurisdictionOf(documentType) is not null)
        {
            var date = input.IssuedAt is { } made ? DateOnly.FromDateTime(made.DateTime) : await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                if (string.Equals(documentType, PosDocumentTypes.CommercialDocument, StringComparison.Ordinal))
                {
                    commercialDocumentId = await CommercialDocumentAsync(order.Id, draft, settlement, cancellationToken).ConfigureAwait(false);
                }
                else
                {
                    invoiceId = await invoicing.IssueAsync(draft, settlement, number, date, cancellationToken).ConfigureAwait(false);
                }
            }
            catch (DomainException problem) when (fromSync)
            {
                return new PosCheckoutAttempt(Result: null, problem);
            }
        }

        order.PosSessionId = draft.Session.Id;
        order.PosTerminalId = draft.Terminal.Id;
        order.SequenceNumber = sequence;
        order.OrderNumber = number;
        order.CustomerId = draft.Customer?.Id;
        order.PriceListId = draft.PriceListId;
        order.SubtotalNet = draft.SubtotalNet;
        order.TotalVat = draft.TotalVat;
        order.TotalGross = draft.TotalGross;
        order.CashRoundingAdjustment = settlement.CashRounding;
        order.ChangeGiven = settlement.ChangeGiven;
        order.Status = invoiceId is null ? PosOrderStatuses.Paid : PosOrderStatuses.Invoiced;
        order.DocumentType = documentType;
        order.LinkedInvoiceId = invoiceId;
        order.CommercialDocumentId = commercialDocumentId;
        order.IssuedAt = input.IssuedAt?.UtcDateTime ?? clock.UtcNow;
        order.Note = input.Note ?? order.Note;
        order.TableLabel = input.TableLabel ?? order.TableLabel;
        order.OfflineReceiptNumber = input.OfflineReceiptNumber;
        order.SyncedAt = fromSync || input.MadeOffline ? clock.UtcNow : null;
        order.SyncConflict = conflicts.Count > 0;
        order.ConflictDetails = PosOrderPresenter.Serialize(conflicts);

        await StoreAsync(order, parked is not null, draft.Lines, settlement, cancellationToken).ConfigureAwait(false);
        await promotions.RecordAsync(order.Id, applied, cancellationToken).ConfigureAwait(false);
        draft.Terminal.LastOrderNumber = sequence;
        draft.Session.TotalSales += draft.TotalGross;
        draft.Session.LastMovementAt = clock.UtcNow;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);

        var dto = await presenter.PresentAsync(order, cancellationToken).ConfigureAwait(false);
        return new PosCheckoutAttempt(new PosOrderResult(dto, Created: true), InvoiceProblem: null);
    }

    private async Task<Guid> CommercialDocumentAsync(Guid orderId, PosOrderDraft draft, PosSettlement settlement, CancellationToken cancellationToken)
    {
        var document = await fiscalDocuments.StageAsync(
            new CommercialDocumentDraft(CommercialDocument.SaleType, [.. draft.Lines.Select(CommercialDocumentLineDraft.From)])
            {
                PosSaleId = orderId,
                PaymentMethod = PosPaymentCodes.Of(settlement.Tenders.Select(t => (t.TenderType, t.Amount))),
                CustomerId = draft.Customer?.Id,
                CustomerFiscalCode = draft.Customer?.FiscalCode,
                CustomerVatNumber = draft.Customer?.VatNumber,
            },
            cancellationToken).ConfigureAwait(false);
        return document.Id;
    }

    private async Task StoreAsync(PosOrder order, bool existing, IReadOnlyList<PosOrderLine> priced, PosSettlement settlement, CancellationToken cancellationToken)
    {
        if (existing)
        {
            foreach (var old in await lines.ListAsync(l => l.PosOrderId == order.Id, cancellationToken).ConfigureAwait(false))
            {
                lines.Remove(old);
            }
        }
        else
        {
            await orders.AddAsync(order, cancellationToken).ConfigureAwait(false);
        }

        foreach (var line in priced)
        {
            line.PosOrderId = order.Id;
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        foreach (var tender in settlement.Tenders)
        {
            await payments.AddAsync(
                new PosPaymentLine
                {
                    PosOrderId = order.Id,
                    TenderType = tender.TenderType,
                    Amount = tender.Amount,
                    CashTendered = tender.CashTendered,
                    ChangeGiven = tender.ChangeGiven,
                    TerminalTransactionRef = tender.Input.TerminalTransactionRef,
                    GiftCardCode = tender.Input.GiftCardCode,
                    LoyaltyPointsRedeemed = tender.Input.LoyaltyPointsRedeemed,
                },
                cancellationToken).ConfigureAwait(false);
        }
    }
}
