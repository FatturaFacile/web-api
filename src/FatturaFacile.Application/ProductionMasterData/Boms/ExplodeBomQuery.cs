// <copyright file="ExplodeBomQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Explodes a revision over all levels.</summary>
/// <param name="Id">The revision.</param>
/// <param name="Quantity">The parent quantity, 1 when empty.</param>
/// <param name="Date">The date of the sub level revisions, today when empty.</param>
public sealed record ExplodeBomQuery(Guid Id, string? Quantity, string? Date) : IQuery<BomExplosionDto>;
