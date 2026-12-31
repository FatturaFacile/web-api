// <copyright file="BillingLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>A line of an invoice or quote as entered.</summary>
public sealed class BillingLineInput
{
    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the quantity.</summary>
    public decimal? Quantity { get; init; }

    /// <summary>Gets the price of one unit, without VAT.</summary>
    public decimal? UnitPrice { get; init; }

    /// <summary>Gets the VAT rate in percent; ignored without VAT.</summary>
    public decimal? VatRate { get; init; }
}
