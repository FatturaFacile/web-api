// <copyright file="WaterfallStep.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>A step from the standard to the actual cost.</summary>
/// <param name="Key">The step.</param>
/// <param name="Type">total or delta.</param>
/// <param name="Value">The value.</param>
public sealed record WaterfallStep(
    string Key,
    string Type,
    decimal Value);
