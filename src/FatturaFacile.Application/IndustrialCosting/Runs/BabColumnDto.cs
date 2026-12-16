// <copyright file="BabColumnDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>A cost center column of the BAB sheet.</summary>
/// <param name="CostCenterId">The center.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Category">The class.</param>
public sealed record BabColumnDto(Guid CostCenterId, string Code, string Name, string Category);
