// <copyright file="BomExplosionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>A multi level explosion.</summary>
/// <param name="BomId">The bill of materials.</param>
/// <param name="Quantity">The parent quantity.</param>
/// <param name="Rows">The lines.</param>
public sealed record BomExplosionDto(Guid BomId, decimal Quantity, IReadOnlyList<BomExplosionRow> Rows);
