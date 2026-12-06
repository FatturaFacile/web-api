// <copyright file="ContactOverviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Insights;

/// <summary>
/// The customer overview of a contact (Laravel "Customer360").
/// </summary>
/// <param name="Contact">The contact.</param>
/// <param name="IncludesGroup">Whether the figures cover the whole group (the contact and its descendants).</param>
/// <param name="AddressesCount">The number of addresses.</param>
/// <param name="PersonsCount">The number of persons.</param>
/// <param name="ChildrenCount">The number of direct child contacts.</param>
/// <param name="Financials">The receivables figures.</param>
public sealed record ContactOverviewDto(
    ContactSummaryDto Contact,
    bool IncludesGroup,
    int AddressesCount,
    int PersonsCount,
    int ChildrenCount,
    ContactFinancialTotals Financials);
