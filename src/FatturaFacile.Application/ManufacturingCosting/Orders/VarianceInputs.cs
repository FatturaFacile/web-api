// <copyright file="VarianceInputs.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>The inputs of the decomposition of an order.</summary>
/// <param name="Materials">The material lines.</param>
/// <param name="Labor">The labor lines.</param>
/// <param name="Machines">The machine lines.</param>
/// <param name="StandardSubcontracting">The standard subcontracting.</param>
/// <param name="ActualSubcontracting">The actual subcontracting.</param>
/// <param name="StandardOverhead">The standard overhead.</param>
/// <param name="AppliedOverhead">The applied overhead.</param>
public sealed record VarianceInputs(
    IReadOnlyList<MaterialVarianceInput> Materials,
    IReadOnlyList<TimeVarianceInput> Labor,
    IReadOnlyList<TimeVarianceInput> Machines,
    decimal StandardSubcontracting,
    decimal ActualSubcontracting,
    decimal StandardOverhead,
    decimal AppliedOverhead);
