// <copyright file="ListPosOrdersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Lists the orders, newest first.</summary>
/// <param name="PosSessionId">The shift filter.</param>
/// <param name="Status">The status filter.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListPosOrdersQuery(Guid? PosSessionId, string? Status, int? Page, int? PerPage) : IRequest<GridPagedResult<PosOrderDto>>;
