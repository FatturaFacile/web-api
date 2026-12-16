// <copyright file="AbcActivityCostDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>The cost a batch takes from an activity pool.</summary>
/// <param name="Pool">The pool code.</param>
/// <param name="Name">The pool name.</param>
/// <param name="DriverVolume">The consumed driver volume.</param>
/// <param name="Rate">The cost per driver unit.</param>
/// <param name="Cost">The cost.</param>
public sealed record AbcActivityCostDto(string Pool, string Name, decimal DriverVolume, decimal Rate, decimal Cost);
