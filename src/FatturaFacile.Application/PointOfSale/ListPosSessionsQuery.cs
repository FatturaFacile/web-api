// <copyright file="ListPosSessionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Lists the shifts, newest first.</summary>
/// <param name="PosTerminalId">The till filter.</param>
/// <param name="Status">The status filter.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListPosSessionsQuery(Guid? PosTerminalId, string? Status, int? Page, int? PerPage) : IRequest<GridPagedResult<PosSessionDto>>;
