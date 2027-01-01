// <copyright file="ListSupplierActivityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Lists the activity log.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Action">The action.</param>
/// <param name="ActorType">The actor kind.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListSupplierActivityQuery(Guid? SupplierId, string? Action, string? ActorType, int? Page, int? PerPage) : IRequest<GridPagedResult<SupplierActivityDto>>;
