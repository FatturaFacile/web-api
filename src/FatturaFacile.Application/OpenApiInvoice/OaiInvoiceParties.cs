// <copyright file="OaiInvoiceParties.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Builds the stored parties of an invoice.</summary>
public static class OaiInvoiceParties
{
    /// <summary>Writes the members that have a value.</summary>
    /// <param name="members">The names and values.</param>
    /// <returns>The JSON object, or <see langword="null"/> when nothing has a value.</returns>
    public static string? Of(params (string Name, string? Value)[] members)
    {
        ArgumentNullException.ThrowIfNull(members);
        var party = new JsonObject(members.Where(m => !string.IsNullOrEmpty(m.Value)).Select(m => KeyValuePair.Create(m.Name, (JsonNode?)m.Value)));
        return party.Count == 0 ? null : party.ToJsonString();
    }
}
