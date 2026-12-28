// <copyright file="ListCatalogQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.Catalogs;

/// <summary>Lists the entries of a catalog.</summary>
/// <param name="Catalog">The catalog name.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListCatalogQuery(string Catalog, GridRequest Grid) : IRequest<GridResult<IReadOnlyDictionary<string, object?>>>;
