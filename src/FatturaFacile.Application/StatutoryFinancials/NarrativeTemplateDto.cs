// <copyright file="NarrativeTemplateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>A narrative text of the screens.</summary>
/// <param name="Key">The key.</param>
/// <param name="Family">IT, CH or ALL.</param>
/// <param name="Title">The title.</param>
/// <param name="Body">The text with its placeholders.</param>
/// <param name="Placeholders">The placeholders.</param>
public sealed record NarrativeTemplateDto(string Key, string Family, string Title, string Body, IReadOnlyList<string> Placeholders);
