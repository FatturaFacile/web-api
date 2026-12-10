// <copyright file="QuoteApprovalTriggers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Stores and reads the thresholds that triggered an approval level (the JSON column "triggers" of "quote_approval_requests").
/// </summary>
public static class QuoteApprovalTriggers
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    /// <summary>
    /// Serializes the triggers of a level for storage.
    /// </summary>
    /// <param name="triggers">The triggers.</param>
    /// <returns>The JSON array.</returns>
    public static string Serialize(IReadOnlyList<QuoteApprovalTrigger> triggers)
    {
        ArgumentNullException.ThrowIfNull(triggers);
        return JsonSerializer.Serialize(triggers, Options);
    }

    /// <summary>
    /// Reads the stored triggers of a level.
    /// </summary>
    /// <param name="json">The stored JSON array, or null.</param>
    /// <returns>The triggers, empty when nothing is stored or the text is not valid.</returns>
    public static IReadOnlyList<QuoteApprovalTrigger> Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<QuoteApprovalTrigger>>(json, Options) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }
}
