// <copyright file="NotesViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Domain.StatutoryFinancials;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Reads the stored notes.</summary>
public static class NotesViews
{
    /// <summary>Shows the notes.</summary>
    /// <param name="notes">The stored notes.</param>
    /// <returns>The notes.</returns>
    public static NotesDto ToDto(StatutoryNotes notes)
    {
        ArgumentNullException.ThrowIfNull(notes);
        return new NotesDto
        {
            Id = notes.Id,
            DossierId = notes.DossierId,
            TaxonomyVersion = notes.TaxonomyVersion,
            QuantitativeTables = Tables(notes),
            NarrativeTextSections = Sections(notes),
            Sources = StatutoryJson.Read<Dictionary<string, string>>(notes.SourcesJson) ?? [with(StringComparer.Ordinal)],
            PopulatedAt = notes.PopulatedAt,
        };
    }

    /// <summary>Reads the tables.</summary>
    /// <param name="notes">The stored notes.</param>
    /// <returns>The tables.</returns>
    public static JsonObject Tables(StatutoryNotes notes)
    {
        ArgumentNullException.ThrowIfNull(notes);
        return JsonNode.Parse(notes.TablesJson) as JsonObject ?? [];
    }

    /// <summary>Reads the narrative sections.</summary>
    /// <param name="notes">The stored notes.</param>
    /// <returns>The sections.</returns>
    public static IReadOnlyList<NarrativeSectionDto> Sections(StatutoryNotes notes)
    {
        ArgumentNullException.ThrowIfNull(notes);
        return StatutoryJson.Read<List<NarrativeSectionDto>>(notes.SectionsJson) ?? [];
    }
}
