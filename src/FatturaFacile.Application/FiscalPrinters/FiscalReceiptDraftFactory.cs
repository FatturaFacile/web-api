// <copyright file="FiscalReceiptDraftFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Builds the draft of a sale from what the till sends.</summary>
/// <param name="orders">The till orders.</param>
/// <param name="orderLines">The lines of the till orders.</param>
/// <param name="payments">The till payments.</param>
/// <param name="transactions">The terminal payments.</param>
public sealed class FiscalReceiptDraftFactory(IRepository<PosOrder> orders, IRepository<PosOrderLine> orderLines, IRepository<PosPaymentLine> payments, IRepository<PaymentTerminalTransaction> transactions)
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

    private static decimal UnitNet(PosOrderLine line) =>
        line.PromotionDiscount == 0m
            ? line.UnitPriceNet * (1m - (line.DiscountPercent / 100m))
            : Math.Round(line.NetAmount / line.Quantity, 4, MidpointRounding.AwayFromZero);

    private static List<ReceiptLine> SentLines(FiscalReceiptInput input) => [.. (input.Lines ?? []).Select(l => l.ToLine())];

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static decimal Capped(decimal amount, decimal total) =>
        amount <= total
            ? amount
            : throw FiscalRule.Broken("payment_terminal_transaction_id", "terminal_amount_exceeds_total", "The terminal payment is higher than the total of the receipt.");

    private async Task<ReceiptDraft> BuildAsync(FiscalReceiptInput input, Guid deviceId, CancellationToken cancellationToken)
    {
        // The stored lines of a till order are what was sold: lines sent with an order are not used.
        var lines = input.PosOrderId is { } order
            ? await OrderLinesAsync(order, cancellationToken).ConfigureAwait(false)
            : SentLines(input);
        var total = lines.Sum(l => l.Gross());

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

    private async Task<List<ReceiptLine>> OrderLinesAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(orderId, cancellationToken).ConfigureAwait(false)
            ?? throw FiscalRule.Broken("pos_order_id", "order_not_found", "The selected order does not exist.");
        if (!PosOrderStatuses.IsSettled(order.Status))
        {
            throw FiscalRule.Broken("pos_order_id", "order_not_settled", "Only a paid order can get a receipt.");
        }

        var rows = await orderLines.ListAsync(l => l.PosOrderId == orderId, cancellationToken).ConfigureAwait(false);

        // The discount is folded into the unit price, so that the receipt line rounds to the same amounts as the order line.
        return [.. rows.OrderBy(l => l.Position).Select(l => new ReceiptLine(l.Description, l.Quantity, UnitNet(l), l.VatRate))];
    }

    private async Task<decimal> ApprovedAmountAsync(Guid deviceId, Guid transactionId, decimal total, CancellationToken cancellationToken)
    {
        var transaction = await transactions.GetByIdAsync(transactionId, cancellationToken).ConfigureAwait(false);
        return transaction?.FiscalDeviceId == deviceId && string.Equals(transaction.Status, TerminalTransactionStatuses.Approved, StringComparison.Ordinal)
            ? Capped(transaction.Amount, total)
            : throw FiscalRule.Broken("payment_terminal_transaction_id", "terminal_not_approved", "The terminal payment is not approved for this device.");
    }
}
