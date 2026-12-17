// <copyright file="CostingOrderOperation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>An operation of a production order.</summary>
/// <param name="Id">The operation.</param>
/// <param name="Sequence">The sequence.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="WorkCenterId">The work center.</param>
/// <param name="LaborRate">The labor rate per hour.</param>
/// <param name="PlannedLaborMinutes">The planned labor minutes.</param>
/// <param name="PlannedSetupMinutes">The planned setup minutes.</param>
/// <param name="PlannedRunMinutes">The planned run minutes.</param>
/// <param name="ActualLaborMinutes">The actual labor minutes.</param>
/// <param name="ActualLaborCost">The actual labor cost.</param>
/// <param name="ActualSetupMinutes">The actual setup minutes.</param>
/// <param name="ActualRunMinutes">The actual run minutes.</param>
public sealed record CostingOrderOperation(
    Guid Id,
    int Sequence,
    string Code,
    string Name,
    Guid WorkCenterId,
    decimal LaborRate,
    decimal PlannedLaborMinutes,
    decimal PlannedSetupMinutes,
    decimal PlannedRunMinutes,
    decimal ActualLaborMinutes,
    decimal ActualLaborCost,
    decimal ActualSetupMinutes,
    decimal ActualRunMinutes);
