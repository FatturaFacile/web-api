// <copyright file="CustomsCertificateLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>A goods line, stored or proposed.</summary>
public sealed record CustomsCertificateLineDto
{
    /// <summary>Gets the identifier of a stored line.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Guid? Id { get; init; }

    /// <summary>Gets the position of a stored line.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? LineNumber { get; init; }

    /// <summary>Gets the invoice line.</summary>
    public Guid? InvoiceItemId { get; init; }

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the tariff code; missing on a proposal that still needs one.</summary>
    public string? HsCode { get; init; }

    /// <summary>Gets the origin criterion.</summary>
    public string OriginCriterion { get; init; } = string.Empty;

    /// <summary>Gets the detail of the criterion.</summary>
    public string? OriginCriterionDetail { get; init; }

    /// <summary>Gets the country of origin.</summary>
    public string? CountryOfOrigin { get; init; }

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the unit of measure.</summary>
    public string? Unit { get; init; }

    /// <summary>Gets the gross mass in kilograms.</summary>
    public decimal? GrossWeightKg { get; init; }

    /// <summary>Gets the value.</summary>
    public decimal Value { get; init; }
}
