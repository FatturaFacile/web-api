// <copyright file="RetailRefunds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.PointOfSale;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>
/// Gives the money of a return back the way the sale was paid: what was spent from gift cards goes back to them, and the
/// rest may only be refunded by a method the payments of the sale cover.
/// </summary>
/// <param name="returns">The returns.</param>
/// <param name="payments">The payments of the sales.</param>
/// <param name="cards">The gift cards.</param>
/// <param name="transactions">The movements of the gift cards.</param>
/// <param name="movements">The drawer movements.</param>
/// <param name="ledger">The gift card ledger.</param>
/// <param name="drawer">The cash drawer.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the one refund, injected.")]
public sealed class RetailRefunds(
    IRepository<RetailReturn> returns,
    IRepository<PosPaymentLine> payments,
    IRepository<RetailGiftCard> cards,
    IRepository<RetailGiftCardTransaction> transactions,
    IRepository<PosCashMovement> movements,
    GiftCardLedger ledger,
    PosCashDrawer drawer,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
{
    /// <summary>The gift card movement of money given back.</summary>
    private const string RefundType = "refund";

    private const string RedeemType = "redeem";

    /// <summary>Stages the refund of a return.</summary>
    /// <param name="record">The return, with its totals and method.</param>
    /// <param name="order">The sale.</param>
    /// <param name="session">The session that takes the return.</param>
    /// <param name="terminal">Its till.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RefundAsync(RetailReturn record, PosOrder order, PosSession session, PosTerminal terminal, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(terminal);
        return RefundCoreAsync(record, order, session, terminal, cancellationToken);
    }

    private async Task RefundCoreAsync(RetailReturn record, PosOrder order, PosSession session, PosTerminal terminal, CancellationToken cancellationToken)
    {
        var earlier = (await returns.ListAsync(r => r.PosSaleId == order.Id && r.Id != record.Id, cancellationToken).ConfigureAwait(false)).ToList();
        var (recredited, moved) = await GiftCardsAsync(record, order, earlier.Sum(r => r.GiftCardRefunded), cancellationToken).ConfigureAwait(false);
        record.GiftCardRefunded = recredited;
        var rest = record.TotalGross - recredited;
        var credit = moved;
        if (rest > 0m)
        {
            var tenders = await payments.ListAsync(p => p.PosOrderId == order.Id, cancellationToken).ConfigureAwait(false);
            decimal Paid(params string[] types) => tenders.Where(t => types.Contains(t.TenderType, StringComparer.Ordinal)).Sum(t => t.Amount);
            var paid = new RetailSalePaid(
                Paid(PosTenderTypes.Cash),
                Paid(PosTenderTypes.CardEft, PosTenderTypes.Twint),
                Paid(PosTenderTypes.CustomerAccount),
                Paid(PosTenderTypes.LoyaltyPoints));
            if (!RetailRefundLimits.Covers(record.RefundMethod, rest, paid, earlier))
            {
                throw new BusinessRuleViolationException(
                    "pos_refund_exceeds_paid",
                    "The sale was not paid this way: choose another refund method.",
                    new Dictionary<string, object?>(StringComparer.Ordinal) { ["method"] = record.RefundMethod, ["amount"] = rest });
            }

            if (string.Equals(record.RefundMethod, RetailRefundMethods.Cash, StringComparison.Ordinal))
            {
                await CashAsync(record, rest, session, terminal, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                record.OtherRefunded = rest;
                credit += string.Equals(record.RefundMethod, RetailRefundMethods.StoreCredit, StringComparison.Ordinal) ? rest : 0m;
            }
        }

        if (credit > 0m)
        {
            record.StoreCreditCode = await StoreCreditAsync(record, order, terminal, credit, cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Gives back what the sale spent from gift cards, first of all. A card that was cancelled or has expired cannot
    /// take it: that share becomes store credit.
    /// </summary>
    /// <param name="record">The return.</param>
    /// <param name="order">The sale.</param>
    /// <param name="earlier">What earlier returns already gave back to gift cards.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The share of the return covered by gift cards, and the part of it that becomes store credit.</returns>
    private async Task<(decimal Recredited, decimal Moved)> GiftCardsAsync(RetailReturn record, PosOrder order, decimal earlier, CancellationToken cancellationToken)
    {
        var history = await transactions.ListAsync(t => t.PosSaleId == order.Id && (t.Type == RedeemType || t.Type == RefundType), cancellationToken).ConfigureAwait(false);
        var spent = history.Where(t => string.Equals(t.Type, RedeemType, StringComparison.Ordinal)).Sum(t => t.Amount);
        var share = Math.Max(0m, Math.Min(record.TotalGross, spent - earlier));
        var left = share;
        var moved = 0m;
        foreach (var group in history.GroupBy(t => t.GiftCardId).OrderBy(g => g.Key))
        {
            var open = group.Sum(t => string.Equals(t.Type, RedeemType, StringComparison.Ordinal) ? t.Amount : -t.Amount);
            var amount = Math.Min(left, open);
            if (amount <= 0m)
            {
                continue;
            }

            var card = (await cards.GetByIdAsync(group.Key, cancellationToken).ConfigureAwait(false))!;
            if (string.Equals(card.Status, RetailGiftCardStatuses.Cancelled, StringComparison.Ordinal) || card.ExpiresAt <= clock.UtcNow)
            {
                moved += amount;
            }
            else
            {
                card.Balance += amount;
                card.Status = RetailGiftCardStatuses.Active;
            }

            await ledger.RecordAsync(card, RefundType, amount, order.Id, record.Number, cancellationToken).ConfigureAwait(false);
            left -= amount;
        }

        return (share - left, moved);
    }

    private async Task CashAsync(RetailReturn record, decimal amount, PosSession session, PosTerminal terminal, CancellationToken cancellationToken)
    {
        var roundCash = string.Equals(PosTerminalSettings.Of(terminal).Rounding.Mode, "chf_005", StringComparison.Ordinal);
        record.CashRefunded = roundCash ? Math.Round(amount * 20m, 0, MidpointRounding.AwayFromZero) / 20m : amount;
        if (record.CashRefunded == 0m)
        {
            return;
        }

        if (await drawer.ExpectedCashAsync(session, cancellationToken).ConfigureAwait(false) < record.CashRefunded)
        {
            throw new BusinessRuleViolationException("pos_cash_drawer_insufficient", "The cash drawer does not hold that much cash.");
        }

        await movements.AddAsync(
            new PosCashMovement
            {
                PosSessionId = session.Id,
                ClientOfflineUuid = record.Id,
                UserId = currentUser.UserId,
                Type = PosCashMovementTypes.CashRefund,
                Amount = record.CashRefunded,
                Reference = record.Number,
                OccurredAt = clock.UtcNow,
            },
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<string> StoreCreditAsync(RetailReturn record, PosOrder order, PosTerminal terminal, decimal amount, CancellationToken cancellationToken)
    {
        var card = new RetailGiftCard
        {
            Code = await ledger.GenerateCodeAsync(RetailGiftCardTypes.StoreCredit, cancellationToken).ConfigureAwait(false),
            Type = RetailGiftCardTypes.StoreCredit,
            InitialAmount = amount,
            Balance = amount,
            Currency = string.Equals(terminal.Jurisdiction, PosJurisdictions.Switzerland, StringComparison.Ordinal) ? "CHF" : "EUR",
            ContactId = order.CustomerId,
        };
        await cards.AddAsync(card, cancellationToken).ConfigureAwait(false);
        await ledger.RecordAsync(card, "issue", card.Balance, order.Id, record.Number, cancellationToken).ConfigureAwait(false);
        return card.Code;
    }
}
