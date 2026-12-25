// <copyright file="DssOperationsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The operational figures of the period.</summary>
/// <param name="BillableHours">The billable hours.</param>
/// <param name="NonBillableHours">The non billable hours.</param>
/// <param name="ValueOut">The value of the goods issued.</param>
/// <param name="UnitCostVarianceValue">The difference from standard cost.</param>
public sealed record DssOperationsDto(decimal BillableHours, decimal NonBillableHours, decimal ValueOut, decimal UnitCostVarianceValue);
