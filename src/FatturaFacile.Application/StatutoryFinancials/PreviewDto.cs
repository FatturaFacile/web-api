// <copyright file="PreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The ministerial style preview of a dossier.</summary>
public sealed record PreviewDto
{
    /// <summary>Gets the heading.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the accounting standard.</summary>
    public string Standard { get; init; } = string.Empty;

    /// <summary>Gets the legal reference.</summary>
    public string LegalReference { get; init; } = string.Empty;

    /// <summary>Gets the decimals.</summary>
    public int Scale { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the taxonomy.</summary>
    public required PreviewTaxonomyDto Taxonomy { get; init; }

    /// <summary>Gets a value indicating whether a comparative year is shown.</summary>
    public bool HasComparative { get; init; }

    /// <summary>Gets the statements.</summary>
    public IReadOnlyList<PreviewSectionDto> Sections { get; init; } = [];

    /// <summary>Gets the notes.</summary>
    public PreviewNotesDto? Notes { get; init; }

    /// <summary>Gets the validation of the current XBRL instance.</summary>
    public JsonNode? Validation { get; init; }

    /// <summary>Gets the start of the XBRL instance.</summary>
    public string XbrlExcerpt { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the excerpt was cut.</summary>
    public bool XbrlTruncated { get; init; }
}
