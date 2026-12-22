// <copyright file="PagoPaFlowNotes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Reads and writes what is found wrong with a flow of the settlement, stored as a JSON array of texts.</summary>
public static class PagoPaFlowNotes
{
    /// <summary>Reads the notes.</summary>
    /// <param name="json">The stored JSON.</param>
    /// <returns>The notes; none when the JSON is empty or not an array of texts.</returns>
    public static IReadOnlyList<string> Read(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<string>>(json) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    /// <summary>Writes the notes.</summary>
    /// <param name="notes">The notes.</param>
    /// <returns>The JSON, or <see langword="null"/> when there is nothing to say.</returns>
    public static string? Write(IReadOnlyList<string> notes)
    {
        ArgumentNullException.ThrowIfNull(notes);
        return notes.Count == 0 ? null : JsonSerializer.Serialize(notes);
    }
}
