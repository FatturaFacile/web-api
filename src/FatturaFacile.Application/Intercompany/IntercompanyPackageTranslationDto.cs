// <copyright file="IntercompanyPackageTranslationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The translation of the foreign entities.
/// </summary>
public sealed record IntercompanyPackageTranslationDto
{
    /// <summary>Gets the translation reserve.</summary>
    public string TranslationReserve { get; init; } = string.Empty;

    /// <summary>Gets the rates of the run.</summary>
    public JsonElement Rates { get; init; }
}
