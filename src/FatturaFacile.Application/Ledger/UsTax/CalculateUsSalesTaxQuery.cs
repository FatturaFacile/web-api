// <copyright file="CalculateUsSalesTaxQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Calculates the sales tax of a sale (Laravel "UsTaxController@calculate").
/// </summary>
public sealed record CalculateUsSalesTaxQuery : IQuery<UsTaxCalculationDto>
{
    /// <summary>
    /// Gets the two letter state code.
    /// </summary>
    public string? State { get; init; }

    /// <summary>
    /// Gets the day of the sale; today when it is not sent.
    /// </summary>
    public DateOnly? Date { get; init; }

    /// <summary>
    /// Gets the amount of the goods.
    /// </summary>
    public decimal? TaxableAmount { get; init; }

    /// <summary>
    /// Gets the shipping charge; zero when it is not sent.
    /// </summary>
    public decimal? ShippingAmount { get; init; }

    /// <summary>
    /// Gets the county of the sale.
    /// </summary>
    public string? County { get; init; }

    /// <summary>
    /// Gets the city of the sale.
    /// </summary>
    public string? City { get; init; }

    /// <summary>
    /// Gets the ZIP code of the sale.
    /// </summary>
    public string? Zip { get; init; }

    /// <summary>
    /// Gets the customer, whose exemption certificates are applied.
    /// </summary>
    public Guid? CustomerId { get; init; }
}
