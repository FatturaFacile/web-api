// <copyright file="BlanketAgreementSchedule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Sales.BlanketAgreements;

/// <summary>
/// Converts the delivery schedule of a blanket agreement line between its stored text and the JSON the API sends back.
/// </summary>
public static class BlanketAgreementSchedule
{
    /// <summary>
    /// Parses a stored delivery schedule.
    /// </summary>
    /// <param name="stored">The stored JSON text, or <see langword="null"/>.</param>
    /// <returns>The JSON value, or <see langword="null"/> when nothing is stored or the text is not JSON.</returns>
    public static JsonElement? Parse(string? stored)
    {
        if (string.IsNullOrWhiteSpace(stored))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(stored);
            return document.RootElement.Clone();
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
