// <copyright file="ListOriginStatusesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Lists the declared origins.</summary>
/// <param name="SupplierId">The supplier id.</param>
/// <param name="ItemId">The item id.</param>
/// <param name="PreferentialStatus">The preferential status.</param>
/// <param name="OriginCountry">The origin country.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
public sealed record ListOriginStatusesQuery(Guid? SupplierId, Guid? ItemId, string? PreferentialStatus, string? OriginCountry, int? Page, int? PerPage) : IRequest<GridPagedResult<OriginStatusDto>>;
