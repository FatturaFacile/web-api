// <copyright file="TaxEngineDictionaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Every text and catalogue of the module in one language.</summary>
/// <param name="Locale">The language.</param>
/// <param name="Texts">The texts of the TAXENG group.</param>
/// <param name="Catalogs">The catalogues.</param>
/// <param name="EuMembers">The Member States.</param>
public sealed record TaxEngineDictionaryDto(
    string Locale,
    IReadOnlyDictionary<string, string> Texts,
    IReadOnlyDictionary<string, IReadOnlyList<TaxCatalogEntryDto>> Catalogs,
    IReadOnlyList<string> EuMembers);
