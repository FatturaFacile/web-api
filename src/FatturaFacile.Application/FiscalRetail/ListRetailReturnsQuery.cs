// <copyright file="ListRetailReturnsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Lists the returns, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="PosSaleId">The sale filter.</param>
/// <param name="PosSessionId">The session filter.</param>
public sealed record ListRetailReturnsQuery(GridRequest Grid, Guid? PosSaleId, Guid? PosSessionId) : IRequest<GridResult<RetailReturnDto>>;
