// <copyright file="GroupOptionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>An entry of a drop-down list: the code and the translation key of its label.</summary>
public sealed record GroupOptionDto
{
    /// <summary>Gets the code.</summary>
    public string Value { get; init; } = string.Empty;

    /// <summary>Gets the translation key.</summary>
    public string LabelKey { get; init; } = string.Empty;
}
