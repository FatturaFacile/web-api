// <copyright file="ExplodeBomMultiLevelQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>Explodes a revision.</summary>
/// <param name="Id">The revision.</param>
/// <param name="Quantity">The parent quantity.</param>
/// <param name="Date">The date of the sub level revisions.</param>
/// <param name="MultiLevel">Whether to explode all levels.</param>
/// <param name="FlattenPhantoms">Whether to flatten phantoms.</param>
public sealed record ExplodeBomMultiLevelQuery(Guid Id, string? Quantity, string? Date, string? MultiLevel, string? FlattenPhantoms) : IQuery<BomMultiLevelExplosionDto>;
