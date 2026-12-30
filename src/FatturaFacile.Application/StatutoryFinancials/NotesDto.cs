// <copyright file="NotesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The notes of a dossier.</summary>
public sealed record NotesDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the dossier.</summary>
    public Guid DossierId { get; init; }

    /// <summary>Gets the taxonomy release.</summary>
    public string? TaxonomyVersion { get; init; }

    /// <summary>Gets the quantitative tables.</summary>
    public JsonObject QuantitativeTables { get; init; } = [];

    /// <summary>Gets the narrative sections.</summary>
    public IReadOnlyList<NarrativeSectionDto> NarrativeTextSections { get; init; } = [];

    /// <summary>Gets the source of each table.</summary>
    public IReadOnlyDictionary<string, string> Sources { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets when the tables were populated.</summary>
    public DateTime? PopulatedAt { get; init; }
}
