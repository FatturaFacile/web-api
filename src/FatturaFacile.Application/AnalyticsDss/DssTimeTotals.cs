// <copyright file="DssTimeTotals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The approved time of a period.</summary>
/// <param name="BillableHours">The billable hours.</param>
/// <param name="NonBillableHours">The non billable hours.</param>
/// <param name="LabourCost">The labour cost in the reporting currency.</param>
public sealed record DssTimeTotals(decimal BillableHours, decimal NonBillableHours, decimal LabourCost);
