// <copyright file="DecodedScan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning.Decoding;

/// <summary>
/// A decoded scan.
/// </summary>
public sealed record DecodedScan
{
    /// <summary>Gets the text as received.</summary>
    public string Raw { get; init; } = string.Empty;

    /// <summary>Gets the text without the symbology identifier.</summary>
    public string Normalized { get; init; } = string.Empty;

    /// <summary>Gets the AIM symbology identifier, if sent.</summary>
    public string? SymbologyIdentifier { get; init; }

    /// <summary>Gets the symbology.</summary>
    public string Symbology { get; init; } = "unknown";

    /// <summary>Gets the kind of code.</summary>
    public string Kind { get; init; } = "code";

    /// <summary>Gets a value indicating whether the code is a GS1 element string.</summary>
    public bool IsGs1 { get; init; }

    /// <summary>Gets the GS1 elements.</summary>
    public IReadOnlyList<Gs1Element> Elements { get; init; } = [];

    /// <summary>Gets the values by name.</summary>
    public IReadOnlyDictionary<string, string> Attributes { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the tag content.</summary>
    public DecodedEpc? Epc { get; init; }

    /// <summary>Gets the errors.</summary>
    public IReadOnlyList<string> Errors { get; init; } = [];

    /// <summary>Gets the warnings.</summary>
    public IReadOnlyList<string> Warnings { get; init; } = [];

    /// <summary>Gets a value indicating whether the code has no error.</summary>
    public bool Valid => Errors.Count == 0;

    /// <summary>Gets a value by name.</summary>
    /// <param name="key">The name.</param>
    /// <returns>The value, or <see langword="null"/>.</returns>
    public string? Attribute(string key) => Attributes.GetValueOrDefault(key);
}
