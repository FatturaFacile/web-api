// <copyright file="ListCatalogItemsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Searches the articles of the price lists.</summary>
/// <param name="Filter">The filter.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
public sealed record ListCatalogItemsQuery(CatalogItemFilter Filter, int? Page, int? PerPage) : IRequest<GridPagedResult<CatalogItemDto>>;
