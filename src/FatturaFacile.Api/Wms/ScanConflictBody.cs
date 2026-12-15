// <copyright file="ScanConflictBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Wms;

/// <summary>
/// The decision on a conflicting offline event.
/// </summary>
public sealed record ScanConflictBody
{
    /// <summary>Gets the decision: "retry", "accept" or "discard".</summary>
    [JsonPropertyName("action")]
    public string? Action { get; init; }

    /// <summary>Gets the note.</summary>
    [JsonPropertyName("note")]
    public string? Note { get; init; }
}
