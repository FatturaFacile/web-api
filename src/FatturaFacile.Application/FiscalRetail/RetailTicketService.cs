// <copyright file="RetailTicketService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PointOfSale;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Turns a retail sale into a till order and checks it out, so both tills share one checkout.</summary>
/// <param name="checkout">The checkout.</param>
/// <param name="sessions">The sessions.</param>
/// <param name="contacts">The contacts.</param>
public sealed class RetailTicketService(PosCheckout checkout, IRepository<PosSession> sessions, IRepository<Contact> contacts)
{
    /// <summary>Sells a ticket. The same client key returns the order already stored.</summary>
    /// <param name="sale">The sale.</param>
    /// <param name="madeOffline">Whether the goods already left the shop.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order.</returns>
    public Task<PosOrderResult> SellAsync(RetailSaleInput sale, bool madeOffline, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sale);
        return SellCoreAsync(sale, madeOffline, cancellationToken);
    }

    private static PosPaymentInput Tender(RetailTicketPaymentInput payment) => payment.Method switch
    {
        RetailPaymentMethods.Cash => new PosPaymentInput(PosTenderTypes.Cash, payment.Amount, CashTendered: payment.Amount),
        RetailPaymentMethods.Card or RetailPaymentMethods.Mobile => new PosPaymentInput(PosTenderTypes.CardEft, payment.Amount, TerminalTransactionRef: payment.Reference),
        RetailPaymentMethods.Twint => new PosPaymentInput(PosTenderTypes.Twint, payment.Amount, TerminalTransactionRef: payment.Reference),
        RetailPaymentMethods.GiftCard or RetailPaymentMethods.Voucher or RetailPaymentMethods.StoreCredit =>
            new PosPaymentInput(PosTenderTypes.GiftCard, payment.Amount, GiftCardCode: payment.Reference),
        _ => new PosPaymentInput(PosTenderTypes.CustomerAccount, payment.Amount),
    };

    private static FieldRuleViolationException Missing(string field) =>
        new("pos_reference_not_found", field, "The selected record does not exist.");

    private async Task<PosOrderResult> SellCoreAsync(RetailSaleInput sale, bool madeOffline, CancellationToken cancellationToken)
    {
        var sessionId = sale.PosSessionId!.Value;
        if (!await sessions.AnyAsync(s => s.Id == sessionId, cancellationToken).ConfigureAwait(false))
        {
            throw Missing("pos_session_id");
        }

        if (sale.ContactId is { } contact && !await contacts.AnyAsync(c => c.Id == contact, cancellationToken).ConfigureAwait(false))
        {
            throw Missing("contact_id");
        }

        var input = new PosOrderInput
        {
            ClientOfflineUuid = sale.ClientUuid ?? Guid.CreateVersion7(),
            PosSessionId = sessionId,
            CustomerId = sale.ContactId,
            IssuedAt = madeOffline ? sale.OfflineCreatedAt : null,
            MadeOffline = madeOffline,
            OfflineReceiptNumber = sale.OfflineReceiptNumber,
            Lines = [.. sale.Items!.Select(i => new PosOrderLineInput(i.ProductId, i.Quantity, Description: i.Description, UnitPriceNet: i.UnitPrice) { TaxRateOverride = i.TaxRate })],
            Payments = [.. (sale.Payments ?? []).Select(Tender)],
        };
        return await checkout.CompleteAsync(input, fromSync: false, cancellationToken).ConfigureAwait(false);
    }
}
