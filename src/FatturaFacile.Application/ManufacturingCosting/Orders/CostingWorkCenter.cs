// <copyright file="CostingWorkCenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>A work center with its machine rates.</summary>
/// <param name="Id">The work center.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="DepartmentCode">The department.</param>
/// <param name="HourlySetupRate">The setup cost per hour.</param>
/// <param name="HourlyRunRate">The run cost per hour.</param>
public sealed record CostingWorkCenter(
    Guid Id,
    string Code,
    string Name,
    string? DepartmentCode,
    decimal HourlySetupRate,
    decimal HourlyRunRate);
