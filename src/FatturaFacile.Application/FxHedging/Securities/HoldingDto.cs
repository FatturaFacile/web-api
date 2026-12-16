// <copyright file="HoldingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>A position of the securities portfolio.</summary>
public sealed record HoldingDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the owning company.</summary>
    public Guid? CompanyId { get; init; }

    /// <summary>Gets the custody bank account.</summary>
    public Guid? CustodyBankAccountId { get; init; }

    /// <summary>Gets the ISIN code.</summary>
    public string IsinCode { get; init; } = string.Empty;

    /// <summary>Gets the name of the security.</summary>
    public string SecurityName { get; init; } = string.Empty;

    /// <summary>Gets the name of the issuer.</summary>
    public string? IssuerName { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the asset class.</summary>
    public string AssetClass { get; init; } = string.Empty;

    /// <summary>Gets the quantity (the nominal of a bond).</summary>
    public decimal QuantityNominal { get; init; }

    /// <summary>Gets the weighted average purchase price.</summary>
    public decimal AveragePurchasePrice { get; init; }

    /// <summary>Gets the current market price.</summary>
    public decimal CurrentMarketPrice { get; init; }

    /// <summary>Gets the day of the market price.</summary>
    public DateOnly? PriceDate { get; init; }

    /// <summary>Gets the accrued coupon (rateo).</summary>
    public decimal AccruedCouponRateo { get; init; }

    /// <summary>Gets the coupon rate, in percent.</summary>
    public decimal? CouponRate { get; init; }

    /// <summary>Gets the coupon frequency.</summary>
    public string CouponFrequency { get; init; } = string.Empty;

    /// <summary>Gets the purchase date.</summary>
    public DateOnly? PurchaseDate { get; init; }

    /// <summary>Gets the maturity date.</summary>
    public DateOnly? MaturityDate { get; init; }

    /// <summary>Gets the unrealised result.</summary>
    public decimal UnrealizedPnl { get; init; }

    /// <summary>Gets the realised result.</summary>
    public decimal RealizedPnl { get; init; }

    /// <summary>Gets the income received.</summary>
    public decimal IncomeReceived { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the time of the last change.</summary>
    public DateTime? UpdatedAt { get; init; }
}
