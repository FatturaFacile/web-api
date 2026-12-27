// <copyright file="ProfileLocaleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The interface language of the signed-in user.</summary>
/// <param name="Locale">The locale code.</param>
public sealed record ProfileLocaleDto(string Locale);
