// <copyright file="ListAccrualsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// Lists the accruals and deferrals, newest cut-off first (Laravel "AccrualController@index").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="AccrualType">The type filter.</param>
/// <param name="CutoffDate">The cut-off date filter.</param>
public sealed record ListAccrualsQuery(GridRequest Grid, string? AccrualType, DateOnly? CutoffDate) : IQuery<GridResult<AccrualDto>>;
