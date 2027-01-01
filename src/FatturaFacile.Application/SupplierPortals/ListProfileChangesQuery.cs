// <copyright file="ListProfileChangesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Lists change requests.</summary>
/// <param name="Status">The status.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
/// <param name="SupplierId">The supplier.</param>
public sealed record ListProfileChangesQuery(string? Status, int? Page, int? PerPage, Guid? SupplierId = null) : IRequest<GridPagedResult<ProfileChangeDto>>;
