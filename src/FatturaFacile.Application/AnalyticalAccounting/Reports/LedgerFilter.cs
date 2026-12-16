// <copyright file="LedgerFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Reports;

/// <summary>What a report asks of the analytical ledger.</summary>
/// <param name="From">The first posting date, or null.</param>
/// <param name="To">The last posting date, or null.</param>
/// <param name="CostCenters">The cost centers a line must be booked on, or null for any.</param>
/// <param name="ProfitCenters">The profit centers a line must be booked on, or null for any.</param>
/// <param name="Project">The project, or null.</param>
/// <param name="ProductLine">The product line, or null.</param>
/// <param name="Elements">The cost element types, or null for all.</param>
public sealed record LedgerFilter(
    DateOnly? From,
    DateOnly? To,
    IReadOnlyCollection<Guid?>? CostCenters = null,
    IReadOnlyCollection<Guid?>? ProfitCenters = null,
    Guid? Project = null,
    Guid? ProductLine = null,
    IReadOnlyCollection<string>? Elements = null);
