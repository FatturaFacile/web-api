// <copyright file="RoutingStep.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.WorkingCalendars;
using FatturaFacile.Domain.Manufacturing;

namespace FatturaFacile.Application.ProductionMasterData.Routings.Calculation;

/// <summary>An operation with what the calculation needs.</summary>
/// <param name="Operation">The operation.</param>
/// <param name="Center">The work center.</param>
/// <param name="MaterialUnitCost">The cost of the consumed lines per produced unit.</param>
/// <param name="Machine">The preferred machine.</param>
/// <param name="Calendar">The working calendar of the work center.</param>
public sealed record RoutingStep(
    ManufacturingOperation Operation,
    ManufacturingWorkCenter Center,
    decimal MaterialUnitCost,
    ManufacturingMachine? Machine = null,
    WorkingCalendarResolver? Calendar = null);
