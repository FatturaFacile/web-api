// <copyright file="PosPaymentInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PointOfSale;
using FluentValidation;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Validates <see cref="PosPaymentInput"/>.</summary>
public sealed class PosPaymentInputValidator : AbstractValidator<PosPaymentInput>
{
    /// <summary>Initializes a new instance of the <see cref="PosPaymentInputValidator"/> class.</summary>
    public PosPaymentInputValidator()
    {
        _ = RuleFor(p => p.TenderType).NotEmpty().Must(t => t is null || PosTenderTypes.All.Contains(t, StringComparer.Ordinal)).OverridePropertyName("tender_type");
        _ = RuleFor(p => p.Amount).NotNull().InclusiveBetween(0m, 99_999_999m).OverridePropertyName("amount");
        _ = RuleFor(p => p.CashTendered).InclusiveBetween(0m, 99_999_999m).OverridePropertyName("cash_tendered");
        _ = RuleFor(p => p.TerminalTransactionRef).MaximumLength(80).OverridePropertyName("terminal_transaction_ref");
        _ = RuleFor(p => p.GiftCardCode).MaximumLength(64).OverridePropertyName("gift_card_code");
        _ = RuleFor(p => p.GiftCardCode).NotEmpty().When(p => string.Equals(p.TenderType, PosTenderTypes.GiftCard, StringComparison.Ordinal)).OverridePropertyName("gift_card_code");
        _ = RuleFor(p => p.LoyaltyPointsRedeemed).InclusiveBetween(0m, 99_999_999m).OverridePropertyName("loyalty_points_redeemed");
    }
}
