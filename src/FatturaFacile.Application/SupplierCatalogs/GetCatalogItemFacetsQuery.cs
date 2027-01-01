// <copyright file="GetCatalogItemFacetsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Counts the facets of an article search.</summary>
/// <param name="Filter">The filter.</param>
public sealed record GetCatalogItemFacetsQuery(CatalogItemFilter Filter) : IRequest<CatalogFacetsDto>;
