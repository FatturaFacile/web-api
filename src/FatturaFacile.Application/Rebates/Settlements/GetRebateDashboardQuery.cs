// <copyright file="GetRebateDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Settlements;

/// <summary>
/// Gets the totals of the rebates module: the agreements by status, the rebate accrued and not settled and the rebate settled per
/// direction, the promotions by state and the agreements about to end (Laravel "SettlementController::summary").
/// </summary>
public sealed record GetRebateDashboardQuery : IQuery<RebateDashboardDto>;
