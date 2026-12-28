// <copyright file="FiscalReceiptDraftFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Builds the draft of a sale from what the till sends.</summary>
/// <param name="orders">The till orders.</param>
/// <param name="payments">The till payments.</param>
/// <param name="transactions">The terminal payments.</param>
public sealed class FiscalReceiptDraftFactory(IRepository<PosOrder> orders, IRepository<PosPaymentLine> payments, IRepository<PaymentTerminalTransaction> transactions)
{
    /// <summary>Builds the draft of a sale.</summary>
    /// <param name="input">The request.</param>
    /// <param name="deviceId">The device.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The draft.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The order or the terminal payment cannot be used.</exception>
    public Task<ReceiptDraft> ForSaleAsync(FiscalReceiptInput input, Guid deviceId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return BuildAsync(input, deviceId, cancellationToken);
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static decimal Capped(decimal amount, decimal total) =>
        amount <= total
            ? amount
            : throw FiscalRule.Broken("payment_terminal_transaction_id", "terminal_amount_exceeds_total", "The terminal payment is higher than the total of the receipt.");

    private async Task<ReceiptDraft> BuildAsync(FiscalReceiptInput input, Guid deviceId, CancellationToken cancellationToken)
    {
        List<ReceiptLine> lines = [.. (input.Lines ?? []).Select(l => l.ToLine())];
        var total = lines.Sum(l => l.Gross());
        if (input.PosOrderId is { } order && !await orders.AnyAsync(o => o.Id == order, cancellationToken).ConfigureAwait(false))
        {
            throw FiscalRule.Broken("pos_order_id", "order_not_found", "The selected order does not exist.");
        }

        var cash = input.CashAmount;
        var electronic = input.ElectronicAmount;
        if (input.PaymentTerminalTransactionId is { } transaction)
        {
            electronic = await ApprovedAmountAsync(deviceId, transaction, total, cancellationToken).ConfigureAwait(false);
            cash = null;
        }
        else if (cash is null && electronic is null && input.PosOrderId is { } paid)
        {
            var tenders = await payments.ListAsync(p => p.PosOrderId == paid && p.TenderType != PosTenderTypes.Cash, cancellationToken).ConfigureAwait(false);
            var card = tenders.Sum(p => p.Amount);
            electronic = card > 0m ? Math.Min(card, total) : null;
        }

        return new ReceiptDraft(FiscalDocumentTypes.SaleReceipt, lines)
        {
            CashAmount = cash,
            ElectronicAmount = electronic,
            LotteryCode = Clean(input.LotteryCode),
            CustomerTaxId = Clean(input.CustomerTaxId),
            PosOrderId = input.PosOrderId,
        };
    }

    private async Task<decimal> ApprovedAmountAsync(Guid deviceId, Guid transactionId, decimal total, CancellationToken cancellationToken)
    {
        var transaction = await transactions.GetByIdAsync(transactionId, cancellationToken).ConfigureAwait(false);
        return transaction?.FiscalDeviceId == deviceId && string.Equals(transaction.Status, "Approved", StringComparison.Ordinal)
            ? Capped(transaction.Amount, total)
            : throw FiscalRule.Broken("payment_terminal_transaction_id", "terminal_not_approved", "The terminal payment is not approved for this device.");
    }
}
