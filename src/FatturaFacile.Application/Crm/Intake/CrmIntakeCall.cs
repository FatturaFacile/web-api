// <copyright file="CrmIntakeCall.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Intake;

/// <summary>A delivery to a public lead address.</summary>
/// <param name="Body">The body exactly as received.</param>
/// <param name="ContentType">The content type.</param>
/// <param name="Headers">The headers, by name without case.</param>
public sealed record CrmIntakeCall(string Body, string? ContentType, IReadOnlyDictionary<string, string> Headers)
{
    /// <summary>Reads a header.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The value, or null when missing or empty.</returns>
    public string? Header(string name) => Headers.TryGetValue(name, out var value) && !string.IsNullOrEmpty(value) ? value : null;
}
