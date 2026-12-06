// <copyright file="GetAccrualSummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// Reads the year-end accruals and deferrals schedule (Laravel "AccrualController@summary").
/// </summary>
public sealed record GetAccrualSummaryQuery : AccrualSummaryFilters, IQuery<AccrualSummaryDto>;
