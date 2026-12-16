// <copyright file="BudgetVolumeVarianceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>The variance split into a volume and a price effect.</summary>
/// <param name="VersionId">The version.</param>
/// <param name="ThroughPeriod">The last period summed.</param>
/// <param name="GroupBy">The grouping.</param>
/// <param name="Rows">The rows.</param>
/// <param name="Totals">The totals.</param>
public sealed record BudgetVolumeVarianceDto(Guid VersionId, int ThroughPeriod, string GroupBy, IReadOnlyList<BudgetVolumeRowDto> Rows, BudgetVolumeTotalsDto Totals);
