// <copyright file="BabRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>A cost tier row of the BAB sheet.</summary>
/// <param name="Key">The tier.</param>
/// <param name="Values">The value by center identifier.</param>
public sealed record BabRowDto(string Key, IReadOnlyDictionary<string, decimal> Values);
