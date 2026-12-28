// <copyright file="PosTenderCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FiscalRetail;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>
/// Checks the gift card, loyalty and account tenders. Gift cards are spent from their ledger; the platform keeps no loyalty card
/// ledger, so those cards are unknown. An online checkout is refused, a sale already made at an offline counter is kept and reported.
/// </summary>
/// <param name="problems">The problem texts.</param>
/// <param name="giftCards">The gift card ledger.</param>
public sealed class PosTenderCheck(PosProblemText problems, GiftCardLedger giftCards)
{
    /// <summary>Checks the payments and spends the gift cards; nothing is saved.</summary>
    /// <param name="payments">The payments of the till.</param>
    /// <param name="draft">The priced cart.</param>
    /// <param name="fromSync">Whether the sale was already made offline.</param>
    /// <param name="orderId">The sale that spends the cards.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payments and conflicts.</returns>
    public Task<PosCheckedPayments> CheckAsync(IReadOnlyList<PosPaymentInput> payments, PosOrderDraft draft, bool fromSync, Guid orderId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payments);
        ArgumentNullException.ThrowIfNull(draft);
        return CheckCoreAsync(payments, draft, fromSync, orderId, cancellationToken);
    }

    private static DomainException? Refusal(PosPaymentInput payment, bool hasCustomer) => payment.TenderType switch
    {
        PosTenderTypes.LoyaltyPoints when hasCustomer => new EntityNotFoundException("pos_loyalty_card_not_found", "No loyalty card.", parameters: null),
        PosTenderTypes.LoyaltyPoints or PosTenderTypes.CustomerAccount when !hasCustomer => new BusinessRuleViolationException("pos_customer_required", "A buyer is required."),
        _ => null,
    };

    private static bool IsCard(string? tender) =>
        string.Equals(tender, PosTenderTypes.GiftCard, StringComparison.Ordinal) || string.Equals(tender, PosTenderTypes.LoyaltyPoints, StringComparison.Ordinal);

    private async Task<PosCheckedPayments> CheckCoreAsync(IReadOnlyList<PosPaymentInput> payments, PosOrderDraft draft, bool fromSync, Guid orderId, CancellationToken cancellationToken)
    {
        var conflicts = new List<PosConflictDto>();
        var pointValue = decimal.Parse(PosTerminalSettings.Of(draft.Terminal).LoyaltyPointValue, System.Globalization.CultureInfo.InvariantCulture);
        var currency = string.Equals(draft.Terminal.Jurisdiction, PosJurisdictions.Switzerland, StringComparison.Ordinal) ? "CHF" : "EUR";
        var checkedPayments = new List<PosPaymentInput>(payments.Count);
        foreach (var payment in payments)
        {
            var refusal = Refusal(payment, draft.Customer is not null);
            if (string.Equals(payment.TenderType, PosTenderTypes.GiftCard, StringComparison.Ordinal) && PosTotals.Money(payment.Amount ?? 0m) is > 0m and var spent)
            {
                refusal = await giftCards.TryRedeemAsync(payment.GiftCardCode, spent, currency, orderId, cancellationToken).ConfigureAwait(false);
            }

            if (refusal is not null)
            {
                if (!fromSync || !IsCard(payment.TenderType))
                {
                    throw refusal;
                }

                conflicts.Add(await problems.ConflictAsync(refusal, cancellationToken).ConfigureAwait(false));
            }

            var points = string.Equals(payment.TenderType, PosTenderTypes.LoyaltyPoints, StringComparison.Ordinal) ? payment.LoyaltyPointsRedeemed : null;
            checkedPayments.Add(points is { } used ? payment with { Amount = PosTotals.Money(used * pointValue) } : payment);
        }

        return new PosCheckedPayments(checkedPayments, conflicts);
    }
}
