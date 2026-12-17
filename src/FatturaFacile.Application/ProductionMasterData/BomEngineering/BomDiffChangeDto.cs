// <copyright file="BomDiffChangeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>A component whose line differs.</summary>
/// <param name="ComponentItemId">The component.</param>
/// <param name="ComponentItemCode">The component code.</param>
/// <param name="Changes">The changed fields.</param>
public sealed record BomDiffChangeDto(Guid ComponentItemId, string ComponentItemCode, IReadOnlyDictionary<string, BomDiffValueDto> Changes);
