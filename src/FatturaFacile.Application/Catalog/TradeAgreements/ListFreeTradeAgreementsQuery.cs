// <copyright file="ListFreeTradeAgreementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Catalog.TradeAgreements;

/// <summary>
/// Lists the free trade agreements by code with the grid protocol ("GET /api/v1/catalog/free-trade-agreements").
/// </summary>
/// <param name="Grid">The grid parameters ("per_page" defaults to 15).</param>
/// <param name="IsActive">Filter on the active flag, when the parameter was sent.</param>
public sealed record ListFreeTradeAgreementsQuery(GridRequest Grid, bool? IsActive = null) : IQuery<GridResult<FreeTradeAgreementDto>>;
