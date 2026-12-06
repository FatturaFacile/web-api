// <copyright file="ListFiscalYearsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.FiscalYears;

/// <summary>
/// Lists the fiscal years of the active tenant, newest year code first, with their periods.
/// </summary>
/// <param name="Grid">The grid request: paging, sorting, filters.</param>
public sealed record ListFiscalYearsQuery(GridRequest Grid) : IQuery<GridResult<FiscalYearDto>>;
