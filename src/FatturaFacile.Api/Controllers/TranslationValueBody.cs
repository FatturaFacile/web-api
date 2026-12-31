// <copyright file="TranslationValueBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Controllers;

/// <summary>The body of one override.</summary>
/// <param name="Locale">The locale.</param>
/// <param name="Value">The text.</param>
public sealed record TranslationValueBody(string? Locale, string? Value);
