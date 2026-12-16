// <copyright file="HoldingFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>The fields shared by the registration and the change of a securities position.</summary>
public abstract record HoldingFields
{
    /// <summary>Gets the company the position belongs to.</summary>
    public Optional<Guid?> CompanyId { get; init; }

    /// <summary>Gets the custody bank account.</summary>
    public Optional<Guid?> CustodyBankAccountId { get; init; }

    /// <summary>Gets the ISIN code.</summary>
    public Optional<string?> IsinCode { get; init; }

    /// <summary>Gets the name of the security.</summary>
    public Optional<string?> SecurityName { get; init; }

    /// <summary>Gets the name of the issuer.</summary>
    public Optional<string?> IssuerName { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the asset class.</summary>
    public Optional<string?> AssetClass { get; init; }

    /// <summary>Gets the coupon rate, in percent.</summary>
    public Optional<decimal?> CouponRate { get; init; }

    /// <summary>Gets the coupon frequency.</summary>
    public Optional<string?> CouponFrequency { get; init; }

    /// <summary>Gets the purchase date.</summary>
    public Optional<DateOnly?> PurchaseDate { get; init; }

    /// <summary>Gets the maturity date.</summary>
    public Optional<DateOnly?> MaturityDate { get; init; }
}
