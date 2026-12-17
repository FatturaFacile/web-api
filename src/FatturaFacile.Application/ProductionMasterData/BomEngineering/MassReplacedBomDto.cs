// <copyright file="MassReplacedBomDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>A revision in which the component is replaced.</summary>
/// <param name="BomId">The revision.</param>
/// <param name="BomNumber">The BOM number.</param>
/// <param name="Revision">The revision label.</param>
/// <param name="NewBomId">The proposed revision.</param>
/// <param name="NewRevision">The proposed label.</param>
/// <param name="EcoId">The engineering change.</param>
/// <param name="EcoNumber">The change number.</param>
public sealed record MassReplacedBomDto(Guid BomId, string BomNumber, string Revision, Guid? NewBomId, string? NewRevision, Guid? EcoId, string? EcoNumber);
