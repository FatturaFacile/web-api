// <copyright file="GenealogyLotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Traceability;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>An output lot traced both ways.</summary>
/// <param name="LotId">The lot.</param>
/// <param name="LotNumber">The lot number.</param>
/// <param name="Backward">The lots it was made from.</param>
/// <param name="Forward">The lots and deliveries it went into.</param>
public sealed record GenealogyLotDto(Guid LotId, string LotNumber, LotTraceNodeDto Backward, LotTraceNodeDto Forward);
