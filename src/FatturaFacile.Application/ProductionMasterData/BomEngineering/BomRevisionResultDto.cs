// <copyright file="BomRevisionResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Application.ProductionMasterData.EngineeringChanges;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>The draft or proposed revision, with its engineering change when there is one.</summary>
/// <param name="Bom">The revision.</param>
/// <param name="EngineeringChange">The change.</param>
public sealed record BomRevisionResultDto(BomDto Bom, EngineeringChangeDto? EngineeringChange);
