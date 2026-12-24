// <copyright file="IntrastatDeclarationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Intrastat;

/// <summary>An INTRASTAT declaration; the sections and lines are present only when the lines are loaded.</summary>
public sealed record IntrastatDeclarationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the flow.</summary>
    public string Flow { get; init; } = string.Empty;

    /// <summary>Gets the model: INTRA-1 for the sales, INTRA-2 for the purchases.</summary>
    public string Model { get; init; } = string.Empty;

    /// <summary>Gets the year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the periodicity.</summary>
    public string Periodicity { get; init; } = string.Empty;

    /// <summary>Gets the month or quarter.</summary>
    public int Period { get; init; }

    /// <summary>Gets the progressive number of the declaration.</summary>
    public int ReferenceNumber { get; init; }

    /// <summary>Gets the content code.</summary>
    public int ContentCode { get; init; }

    /// <summary>Gets the special case code.</summary>
    public int SpecialCaseCode { get; init; }

    /// <summary>Gets the VAT number of the obligated party.</summary>
    public string? ObligatedVatNumber { get; init; }

    /// <summary>Gets the VAT number of the delegate.</summary>
    public string? DelegateVatNumber { get; init; }

    /// <summary>Gets a value indicating whether the declaration carries statistical data.</summary>
    public bool IncludesStatisticalData { get; init; }

    /// <summary>Gets a value indicating whether the annual flows are above 20 million euro.</summary>
    [JsonPropertyName("has_annual_flows_above_20_million")]
    public bool HasAnnualFlowsAbove20Million { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets when the declaration was validated.</summary>
    public DateTime? ValidatedAt { get; init; }

    /// <summary>Gets when the declaration was submitted.</summary>
    public DateTime? SubmittedAt { get; init; }

    /// <summary>Gets the protocol number of the customs agency.</summary>
    public string? ProtocolNumber { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the name of the last exported file.</summary>
    public string? LastExportFileName { get; init; }

    /// <summary>Gets when the declaration was last exported.</summary>
    public DateTime? LastExportedAt { get; init; }

    /// <summary>Gets the report of the generation.</summary>
    public JsonElement? GenerationReport { get; init; }

    /// <summary>Gets the count and total of each section.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<IntrastatSectionDto>? Sections { get; init; }

    /// <summary>Gets the lines.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<IntrastatLineDto>? Lines { get; init; }

    /// <summary>Gets when the declaration was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when the declaration was last changed.</summary>
    public DateTime? UpdatedAt { get; init; }
}
