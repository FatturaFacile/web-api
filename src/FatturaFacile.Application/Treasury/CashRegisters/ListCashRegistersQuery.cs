// <copyright file="ListCashRegistersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.CashRegisters;

/// <summary>
/// Lists the cash registers, by code ("GET /api/v1/treasury/cash-registers").
/// </summary>
/// <param name="Grid">The grid request: paging, sorting and the "grid_values" mode.</param>
public sealed record ListCashRegistersQuery(GridRequest Grid) : IQuery<GridResult<CashRegisterDto>>;
