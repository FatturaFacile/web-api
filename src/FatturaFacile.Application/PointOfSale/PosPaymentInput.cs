// <copyright file="PosPaymentInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>One tender of a split payment.</summary>
/// <param name="TenderType">The tender.</param>
/// <param name="Amount">The amount.</param>
/// <param name="CashTendered">The cash handed over.</param>
/// <param name="TerminalTransactionRef">The payment terminal reference.</param>
/// <param name="GiftCardCode">The gift card.</param>
/// <param name="LoyaltyPointsRedeemed">The points used.</param>
public sealed record PosPaymentInput(
    string? TenderType,
    decimal? Amount,
    decimal? CashTendered = null,
    string? TerminalTransactionRef = null,
    string? GiftCardCode = null,
    decimal? LoyaltyPointsRedeemed = null);
