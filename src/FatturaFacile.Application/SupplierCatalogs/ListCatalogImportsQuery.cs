// <copyright file="ListCatalogImportsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Lists the import runs, newest first.</summary>
/// <param name="Status">The status.</param>
/// <param name="SupplierId">The supplier id.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
public sealed record ListCatalogImportsQuery(string? Status, Guid? SupplierId, int? Page, int? PerPage) : IRequest<GridPagedResult<CatalogImportDto>>;
