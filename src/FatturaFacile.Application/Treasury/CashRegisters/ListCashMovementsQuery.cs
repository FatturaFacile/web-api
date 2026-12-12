// <copyright file="ListCashMovementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.CashRegisters;

/// <summary>
/// Lists the movements of a cash register, the latest first ("GET /api/v1/treasury/cash-registers/{id}/movements").
/// </summary>
/// <param name="CashRegisterId">The cash register.</param>
/// <param name="Grid">The grid request: paging, sorting and the "grid_values" mode.</param>
public sealed record ListCashMovementsQuery(Guid CashRegisterId, GridRequest Grid) : IQuery<GridResult<CashMovementDto>>;
