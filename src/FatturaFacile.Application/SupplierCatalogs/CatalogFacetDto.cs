// <copyright file="CatalogFacetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>One value of a facet and the number of articles having it.</summary>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Count">The count.</param>
public sealed record CatalogFacetDto(string Code, string? Name, int Count);
