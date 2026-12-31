// <copyright file="CustomFieldDictionaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields;

/// <summary>The texts and lists of the module.</summary>
/// <param name="Locale">The language of the texts.</param>
/// <param name="Texts">Every CUSTOM_FIELDS text.</param>
/// <param name="Catalogs">The closed lists.</param>
public sealed record CustomFieldDictionaryDto(string Locale, IReadOnlyDictionary<string, string> Texts, CustomFieldCatalogsDto Catalogs);
