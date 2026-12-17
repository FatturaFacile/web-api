// <copyright file="TimeVarianceInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>A labor or machine line to decompose.</summary>
/// <param name="Key">The line key.</param>
/// <param name="Label">The label.</param>
/// <param name="WorkCenterId">The work center.</param>
/// <param name="DepartmentCode">The department.</param>
/// <param name="StandardMinutes">The standard minutes for the output.</param>
/// <param name="StandardRate">The standard rate per hour.</param>
/// <param name="ActualMinutes">The actual minutes.</param>
/// <param name="ActualCost">The actual cost.</param>
public sealed record TimeVarianceInput(
    string Key,
    string? Label,
    Guid? WorkCenterId,
    string? DepartmentCode,
    decimal StandardMinutes,
    decimal StandardRate,
    decimal ActualMinutes,
    decimal ActualCost);
