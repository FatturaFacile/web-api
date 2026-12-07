// <copyright file="ListWithholdingSettlementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Withholding;

/// <summary>
/// Lists the withholding settlements, latest month first (Laravel "WithholdingSettlementController@index").
/// </summary>
/// <param name="Grid">The grid request (page, sort, filters).</param>
/// <param name="Year">The year filter.</param>
/// <param name="Status">The status filter.</param>
public sealed record ListWithholdingSettlementsQuery(GridRequest Grid, int? Year, string? Status) : IQuery<GridResult<WithholdingSettlementDto>>;
