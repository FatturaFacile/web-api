// <copyright file="ListRebateSettlementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Settlements;

/// <summary>
/// Lists the settlements, the latest first (Laravel "SettlementController::index").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="AgreementId">The agreement to keep, as sent.</param>
public sealed record ListRebateSettlementsQuery(GridRequest Grid, string? AgreementId) : IQuery<GridResult<RebateSettlementDto>>;
