// <copyright file="CatalogFacetsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The facets of the article search.</summary>
/// <param name="EtimClasses">The etim classes.</param>
/// <param name="MerchandiseGroups">The merchandise groups.</param>
/// <param name="Suppliers">The suppliers.</param>
public sealed record CatalogFacetsDto(IReadOnlyList<CatalogFacetDto> EtimClasses, IReadOnlyList<CatalogFacetDto> MerchandiseGroups, IReadOnlyList<CatalogFacetDto> Suppliers);
