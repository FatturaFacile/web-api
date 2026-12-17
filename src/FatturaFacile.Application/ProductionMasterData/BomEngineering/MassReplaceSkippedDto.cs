// <copyright file="MassReplaceSkippedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>A revision that was not changed.</summary>
/// <param name="BomId">The revision.</param>
/// <param name="BomNumber">The BOM number.</param>
/// <param name="Reason">The reason code.</param>
public sealed record MassReplaceSkippedDto(Guid BomId, string BomNumber, string Reason);
