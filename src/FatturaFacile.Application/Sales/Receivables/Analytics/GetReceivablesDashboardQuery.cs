// <copyright file="GetReceivablesDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Builds the receivables dashboard (Laravel "ReceivablesDashboardService::summary"): the indicators, the aging and the
/// customers blocked by the credit policy.
/// </summary>
/// <param name="Currency">The currency of the figures; the default currency of the tenant when empty.</param>
public sealed record GetReceivablesDashboardQuery(string? Currency = null) : IQuery<ReceivablesDashboardDto>;
