// <copyright file="LetterCatalogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Letters;

/// <summary>The defaults and the templates of a letter in one language.</summary>
/// <param name="Salutation">The default salutation.</param>
/// <param name="Closing">The default closing formula.</param>
/// <param name="Templates">The templates.</param>
public sealed record LetterCatalogDto(string Salutation, string Closing, IReadOnlyList<LetterTemplateDto> Templates);
