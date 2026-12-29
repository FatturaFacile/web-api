// <copyright file="BillingDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>
/// Reads the few fields of a stored draft that the server needs. The draft is the state of the form as the client keeps
/// it, so a missing or unexpected value is read as empty.
/// </summary>
internal static class BillingDraft
{
    /// <summary>Gets a text.</summary>
    /// <param name="draft">The content of the draft.</param>
    /// <param name="name">The property.</param>
    /// <returns>The text, or an empty one.</returns>
    public static string Text(JsonElement draft, string name) =>
        Property(draft, name) is { ValueKind: JsonValueKind.String } value ? value.GetString()! : string.Empty;

    /// <summary>Gets the name of the customer.</summary>
    /// <param name="draft">The content of the draft.</param>
    /// <returns>The name, or an empty one.</returns>
    public static string Customer(JsonElement draft) => Property(draft, "customer") is { } customer ? Text(customer, "name") : string.Empty;

    /// <summary>Gets the total the form showed.</summary>
    /// <param name="draft">The content of the draft.</param>
    /// <returns>The total, or zero.</returns>
    public static decimal Total(JsonElement draft) =>
        Property(draft, "total") is { ValueKind: JsonValueKind.Number } value && value.TryGetDecimal(out var total) ? total : 0m;

    /// <summary>Gets a property.</summary>
    /// <param name="draft">The content of the draft.</param>
    /// <param name="name">The property.</param>
    /// <returns>The value, or <see langword="null"/>.</returns>
    public static JsonElement? Property(JsonElement draft, string name) =>
        draft.ValueKind == JsonValueKind.Object && draft.TryGetProperty(name, out var value) ? value : null;

    /// <summary>Reads the content of a draft.</summary>
    /// <param name="payload">The stored JSON.</param>
    /// <returns>The content.</returns>
    public static JsonElement Parse(string payload)
    {
        using var document = JsonDocument.Parse(payload);
        return document.RootElement.Clone();
    }
}
