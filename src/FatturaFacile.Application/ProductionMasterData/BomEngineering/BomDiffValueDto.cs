// <copyright file="BomDiffValueDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>A changed value.</summary>
/// <param name="From">The value before.</param>
/// <param name="To">The value after.</param>
public sealed record BomDiffValueDto(object? From, object? To);
