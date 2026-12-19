// <copyright file="DmsExtractionJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using AutoMapper;
using FatturaFacile.Domain.DocumentManagement;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Reads and writes the fields of an extraction.</summary>
public static class DmsExtractionJson
{
    /// <summary>Writes the fields as a JSON object.</summary>
    /// <typeparam name="TValue">The type of the values: text, or nullable text.</typeparam>
    /// <param name="fields">The fields.</param>
    /// <returns>The JSON.</returns>
    public static string Write<TValue>(IReadOnlyDictionary<string, TValue> fields)
    {
        ArgumentNullException.ThrowIfNull(fields);
        return JsonSerializer.Serialize(fields);
    }

    /// <summary>Builds the view of an extraction.</summary>
    /// <param name="mapper">The mapper.</param>
    /// <param name="extraction">The extraction.</param>
    /// <returns>The view.</returns>
    public static DmsExtractionDto Present(IMapper mapper, DmsExtraction extraction)
    {
        ArgumentNullException.ThrowIfNull(mapper);
        ArgumentNullException.ThrowIfNull(extraction);
        return mapper.Map<DmsExtractionDto>(extraction) with
        {
            ProposedFields = Read(extraction.ProposedFieldsJson) ?? new JsonObject(),
            ConfirmedFields = extraction.ConfirmedFieldsJson is null ? null : Read(extraction.ConfirmedFieldsJson),
        };
    }

    private static JsonNode? Read(string json)
    {
        try
        {
            return JsonNode.Parse(json);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
