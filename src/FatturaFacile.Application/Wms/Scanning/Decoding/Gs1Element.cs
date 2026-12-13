// <copyright file="Gs1Element.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning.Decoding;

/// <summary>
/// One decoded GS1 element.
/// </summary>
/// <param name="Ai">The application identifier.</param>
/// <param name="Key">The name of the value.</param>
/// <param name="Kind">The kind of value.</param>
/// <param name="Raw">The text as scanned.</param>
/// <param name="Value">The value, with dates and measures converted.</param>
/// <param name="Unit">The unit of measure, if any.</param>
/// <param name="Valid">Whether the value respects its format.</param>
/// <param name="Error">Why it does not.</param>
public sealed record Gs1Element(string Ai, string Key, string Kind, string Raw, string Value, string? Unit, bool Valid, string? Error);
