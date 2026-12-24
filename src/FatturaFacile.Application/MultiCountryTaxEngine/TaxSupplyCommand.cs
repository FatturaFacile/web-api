// <copyright file="TaxSupplyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>The facts of a supply, shared by the resolution, the UBL document and the reporting record.</summary>
public abstract record TaxSupplyCommand
{
    /// <summary>Gets the country of the seller.</summary>
    public string? SellerCountry { get; init; }

    /// <summary>Gets the country of the buyer.</summary>
    public string? BuyerCountry { get; init; }

    /// <summary>Gets the buyer type.</summary>
    public string? BuyerType { get; init; }

    /// <summary>Gets the product category.</summary>
    public string? ProductCategory { get; init; }

    /// <summary>Gets the supply date.</summary>
    public DateOnly? SupplyDate { get; init; }

    /// <summary>Gets the net amount.</summary>
    public decimal? NetAmount { get; init; }

    /// <summary>Gets the rate type; "standard" when empty.</summary>
    public string? RateType { get; init; }

    /// <summary>Gets the VAT number of the buyer.</summary>
    public string? BuyerVatNumber { get; init; }

    /// <summary>Gets the EU distance sales of the year in euro.</summary>
    public decimal? EuDistanceSalesYtdEur { get; init; }

    /// <summary>Gets the Swiss mail-order sales of the year in francs.</summary>
    public decimal? ChMailOrderSalesYtdChf { get; init; }

    /// <summary>Gets a value indicating whether the seller is registered for the One Stop Shop.</summary>
    public bool? OssRegistered { get; init; }

    /// <summary>Gets a value indicating whether the seller is registered for the Import One Stop Shop.</summary>
    public bool? IossRegistered { get; init; }

    /// <summary>Gets the invoice number.</summary>
    public string? InvoiceNumber { get; init; }

    /// <summary>Gets the invoice currency; euro when empty.</summary>
    public string? CurrencyCode { get; init; }

    /// <summary>Gets the issue date; today when empty.</summary>
    public DateOnly? IssueDate { get; init; }

    /// <summary>Gets the invoice.</summary>
    public Guid? InvoiceId { get; init; }
}
