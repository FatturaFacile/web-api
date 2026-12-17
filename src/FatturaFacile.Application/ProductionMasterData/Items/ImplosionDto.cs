// <copyright file="ImplosionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>The implosion of an item.</summary>
/// <param name="ItemId">The item.</param>
/// <param name="ItemCode">The code.</param>
/// <param name="Date">The date of the effective revisions.</param>
/// <param name="Parents">The parents at every level.</param>
/// <param name="TopLevel">The final products.</param>
public sealed record ImplosionDto(Guid ItemId, string ItemCode, DateOnly Date, IReadOnlyList<ImplosionParentDto> Parents, IReadOnlyList<ImplosionTopDto> TopLevel);
