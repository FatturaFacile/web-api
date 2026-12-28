// <copyright file="ListPosZReportsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Lists the Z reports, newest first.</summary>
/// <param name="PosTerminalId">The till filter.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListPosZReportsQuery(Guid? PosTerminalId, int? Page, int? PerPage) : IRequest<GridPagedResult<PosZReportDto>>;
