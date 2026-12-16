// <copyright file="RunCostCenterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>The center of a result.</summary>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Category">The class.</param>
public sealed record RunCostCenterDto(string Code, string Name, string Category);
