// <copyright file="ContactStatisticsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Insights;

/// <summary>
/// The receivables statistics of a contact.
/// </summary>
/// <param name="ContactId">The contact.</param>
/// <param name="Totals">The receivables totals.</param>
public sealed record ContactStatisticsDto(Guid ContactId, ContactFinancialTotals Totals);
