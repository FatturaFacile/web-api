// <copyright file="IntrastatLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intrastat;

/// <summary>A line of an INTRASTAT declaration.</summary>
public sealed record IntrastatLineDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the section (1-4).</summary>
    public int Section { get; init; }

    /// <summary>Gets the progressive number of the line in its section.</summary>
    public int LineNumber { get; init; }

    /// <summary>Gets the country of the partner.</summary>
    public string? PartnerCountryCode { get; init; }

    /// <summary>Gets the VAT number of the partner.</summary>
    public string? PartnerVatNumber { get; init; }

    /// <summary>Gets the amount in euro.</summary>
    public long? AmountEur { get; init; }

    /// <summary>Gets the amount in the currency of the invoice.</summary>
    public long? AmountCurrency { get; init; }

    /// <summary>Gets the first part of the nature of the transaction.</summary>
    public string? TransactionNatureA { get; init; }

    /// <summary>Gets the second part of the nature of the transaction.</summary>
    public string? TransactionNatureB { get; init; }

    /// <summary>Gets the CN8 code of the goods.</summary>
    public string? Cn8Code { get; init; }

    /// <summary>Gets the net mass in kilograms.</summary>
    public long? NetMassKg { get; init; }

    /// <summary>Gets the supplementary units.</summary>
    public long? SupplementaryUnits { get; init; }

    /// <summary>Gets the statistical value in euro.</summary>
    public long? StatisticalValueEur { get; init; }

    /// <summary>Gets the delivery terms.</summary>
    public string? DeliveryTerms { get; init; }

    /// <summary>Gets the mode of transport.</summary>
    public string? TransportMode { get; init; }

    /// <summary>Gets the country of the goods.</summary>
    public string? GoodsCountryCode { get; init; }

    /// <summary>Gets the country of origin.</summary>
    public string? OriginCountryCode { get; init; }

    /// <summary>Gets the province.</summary>
    public string? ProvinceCode { get; init; }

    /// <summary>Gets the number of the invoice.</summary>
    public string? InvoiceNumber { get; init; }

    /// <summary>Gets the date of the invoice.</summary>
    public DateOnly? InvoiceDate { get; init; }

    /// <summary>Gets the CPA code of the service.</summary>
    public string? ServiceCode { get; init; }

    /// <summary>Gets the way the service is supplied.</summary>
    public string? SupplyMode { get; init; }

    /// <summary>Gets the way the service is paid.</summary>
    public string? PaymentMethod { get; init; }

    /// <summary>Gets the country of payment.</summary>
    public string? PaymentCountryCode { get; init; }

    /// <summary>Gets the corrected month.</summary>
    public int? CorrectedMonth { get; init; }

    /// <summary>Gets the corrected quarter.</summary>
    public int? CorrectedQuarter { get; init; }

    /// <summary>Gets the corrected year.</summary>
    public int? CorrectedYear { get; init; }

    /// <summary>Gets the sign of a correction.</summary>
    public string? Sign { get; init; }

    /// <summary>Gets the customs section of the corrected line.</summary>
    public string? CorrectedCustomsSection { get; init; }

    /// <summary>Gets the protocol year of the corrected line.</summary>
    public int? CorrectedProtocolYear { get; init; }

    /// <summary>Gets the protocol number of the corrected line.</summary>
    public string? CorrectedProtocolNumber { get; init; }

    /// <summary>Gets the number of the corrected line.</summary>
    public int? CorrectedLineNumber { get; init; }

    /// <summary>Gets a value indicating whether the line cancels a line of an earlier declaration.</summary>
    public bool IsCancellation { get; init; }

    /// <summary>Gets the documents the line comes from.</summary>
    public IReadOnlyList<string> SourceDocuments { get; init; } = [];
}
