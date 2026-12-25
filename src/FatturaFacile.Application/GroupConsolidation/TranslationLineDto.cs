// <copyright file="TranslationLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A translated row.</summary>
public sealed record TranslationLineDto
{
    /// <summary>Gets the source account.</summary>
    public string AccountCode { get; init; } = string.Empty;

    /// <summary>Gets the nature.</summary>
    public string Nature { get; init; } = string.Empty;

    /// <summary>Gets the local balance.</summary>
    public string LocalBalance { get; init; } = string.Empty;

    /// <summary>Gets the rate type.</summary>
    public string RateTypeApplied { get; init; } = string.Empty;

    /// <summary>Gets the rate.</summary>
    public string Rate { get; init; } = string.Empty;

    /// <summary>Gets the translated balance.</summary>
    public string TranslatedBalance { get; init; } = string.Empty;
}
