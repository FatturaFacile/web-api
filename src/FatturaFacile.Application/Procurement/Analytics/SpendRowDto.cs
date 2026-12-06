// <copyright file="SpendRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Analytics;

/// <summary>
/// The purchase spend of one supplier, supplier category or cost centre (Laravel "ProcurementAnalyticsService::spend").
/// </summary>
/// <param name="Key">The identifier of the group, or <see langword="null"/> for the orders without one.</param>
/// <param name="Label">The label of the group (supplier name, category name or cost centre).</param>
/// <param name="Orders">The number of orders.</param>
/// <param name="Spend">The net spend converted with the exchange rate of the orders, with two decimals.</param>
public sealed record SpendRowDto(string? Key, string? Label, int Orders, string Spend);
