// <copyright file="ListCashClosingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.CashRegisters;

/// <summary>
/// Lists the closings of a cash register, the latest first ("GET /api/v1/treasury/cash-registers/{id}/closings").
/// </summary>
/// <param name="CashRegisterId">The cash register.</param>
/// <param name="Grid">The grid request: paging, sorting and the "grid_values" mode.</param>
public sealed record ListCashClosingsQuery(Guid CashRegisterId, GridRequest Grid) : IQuery<GridResult<CashClosingDto>>;
