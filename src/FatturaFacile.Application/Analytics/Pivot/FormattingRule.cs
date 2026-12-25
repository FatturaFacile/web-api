// <copyright file="FormattingRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Analytics.Pivot;

/// <summary>A conditional formatting rule, with tokens instead of free colours.</summary>
/// <param name="Target">The value it looks at.</param>
/// <param name="Operator">The comparison.</param>
/// <param name="Value">The first bound.</param>
/// <param name="Value2">The second bound of "between".</param>
/// <param name="Background">The background token.</param>
/// <param name="Text">The text token.</param>
public sealed record FormattingRule(
    [property: JsonPropertyName("target")] string Target,
    [property: JsonPropertyName("operator")] string Operator,
    [property: JsonPropertyName("value")] string Value,
    [property: JsonPropertyName("value2")] string? Value2,
    [property: JsonPropertyName("background")] string Background,
    [property: JsonPropertyName("text")] string Text);
