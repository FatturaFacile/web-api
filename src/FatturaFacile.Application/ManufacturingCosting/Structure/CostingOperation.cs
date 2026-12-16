// <copyright file="CostingOperation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Structure;

/// <summary>A routing operation with the rates of its work center.</summary>
/// <param name="Id">The operation.</param>
/// <param name="Code">The operation code.</param>
/// <param name="Name">The name.</param>
/// <param name="CostCenterId">The cost center of the work center.</param>
/// <param name="IsSubcontracted">Whether the operation is subcontracted.</param>
/// <param name="SubcontractUnitCost">The agreed cost per unit.</param>
/// <param name="SetupTimeMinutes">The setup minutes.</param>
/// <param name="RunTimeMinutesPerUnit">The machine minutes per unit.</param>
/// <param name="LaborTimeMinutesPerUnit">The labor minutes per unit, the run time when zero.</param>
/// <param name="HourlyLaborRate">The hourly labor rate.</param>
/// <param name="HourlySetupRate">The hourly setup rate.</param>
/// <param name="HourlyMachineRate">The hourly machine run rate.</param>
/// <param name="HourlyOverheadRate">The hourly overhead rate.</param>
public sealed record CostingOperation(
    Guid Id,
    string Code,
    string Name,
    Guid? CostCenterId,
    bool IsSubcontracted,
    decimal SubcontractUnitCost,
    decimal SetupTimeMinutes,
    decimal RunTimeMinutesPerUnit,
    decimal LaborTimeMinutesPerUnit,
    decimal HourlyLaborRate,
    decimal HourlySetupRate,
    decimal HourlyMachineRate,
    decimal HourlyOverheadRate);
