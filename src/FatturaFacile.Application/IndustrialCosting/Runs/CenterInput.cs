// <copyright file="CenterInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.IndustrialCosting.Allocation;
using FatturaFacile.Domain.IndustrialCosting;

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>What a center brings into a run.</summary>
/// <param name="Center">The center.</param>
/// <param name="Variable">The variable costs.</param>
/// <param name="Imputed">The imputed costs.</param>
/// <param name="ActualHours">The actual hours.</param>
/// <param name="StandardHours">The standard hours allowed.</param>
public sealed record CenterInput(IndustrialCostCenter Center, decimal Variable, ImputedCosts Imputed, decimal ActualHours, decimal StandardHours)
{
    /// <summary>Gets the primary costs.</summary>
    public decimal Primary => Center.FixedCostPool + Variable + Imputed.Total;
}
