// <copyright file="GetReceivablesDsoQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Calculates the days sales outstanding of the tenant or of one customer.
/// </summary>
/// <param name="CustomerId">Restricts the calculation to a customer.</param>
/// <param name="Currency">The currency; the default currency of the tenant when empty.</param>
/// <param name="PeriodDays">The raw length of the period in days (1 to 3660); 90 when empty.</param>
public sealed record GetReceivablesDsoQuery(Guid? CustomerId = null, string? Currency = null, string? PeriodDays = null) : IQuery<DsoDto>;
