// <copyright file="TaxWordingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>The invoice wording in one language.</summary>
/// <param name="Locale">The language.</param>
/// <param name="Text">The wording.</param>
public sealed record TaxWordingDto(
    string Locale,
    string? Text);
