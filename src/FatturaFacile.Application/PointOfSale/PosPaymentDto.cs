// <copyright file="PosPaymentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>A payment line as returned by the API.</summary>
public sealed record PosPaymentDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the tender.</summary>
    public string TenderType { get; init; } = string.Empty;

    /// <summary>Gets the value applied to the order.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets the cash handed over.</summary>
    public decimal? CashTendered { get; init; }

    /// <summary>Gets the change.</summary>
    public decimal? ChangeGiven { get; init; }

    /// <summary>Gets the payment terminal reference.</summary>
    public string? TerminalTransactionRef { get; init; }

    /// <summary>Gets the gift card.</summary>
    public string? GiftCardCode { get; init; }

    /// <summary>Gets the loyalty points used.</summary>
    public decimal? LoyaltyPointsRedeemed { get; init; }
}
