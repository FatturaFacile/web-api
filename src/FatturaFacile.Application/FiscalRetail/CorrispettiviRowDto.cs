// <copyright file="CorrispettiviRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The takings of one day, VAT rate and nature.</summary>
public sealed record CorrispettiviRowDto
{
    /// <summary>Gets the day.</summary>
    public DateOnly BusinessDate { get; init; }

    /// <summary>Gets the VAT rate.</summary>
    public decimal TaxRate { get; init; }

    /// <summary>Gets the nature, empty when VAT is charged.</summary>
    public string VatNature { get; init; } = string.Empty;

    /// <summary>Gets the net sales.</summary>
    public decimal SalesNet { get; init; }

    /// <summary>Gets the sales VAT.</summary>
    public decimal SalesTax { get; init; }

    /// <summary>Gets the gross sales.</summary>
    public decimal SalesGross { get; init; }

    /// <summary>Gets the voided amount.</summary>
    public decimal VoidedGross { get; init; }

    /// <summary>Gets the returned amount.</summary>
    public decimal ReturnedGross { get; init; }

    /// <summary>Gets the net total.</summary>
    public decimal TotalNet { get; init; }

    /// <summary>Gets the VAT total.</summary>
    public decimal TotalTax { get; init; }

    /// <summary>Gets the gross total.</summary>
    public decimal TotalGross { get; init; }

    /// <summary>Gets the number of documents.</summary>
    public int DocumentCount { get; init; }

    /// <summary>Gets the transmission channel; null while the day is open.</summary>
    public string? Gateway { get; init; }

    /// <summary>Gets the transmission status.</summary>
    public string? GatewayStatus { get; init; }

    /// <summary>Gets the channel reference.</summary>
    public string? GatewayReference { get; init; }

    /// <summary>Gets the last transmission error.</summary>
    public string? GatewayError { get; init; }

    /// <summary>Gets when the day was closed.</summary>
    public DateTime? ClosedAt { get; init; }
}
