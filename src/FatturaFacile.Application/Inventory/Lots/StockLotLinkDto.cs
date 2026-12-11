// <copyright file="StockLotLinkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// A genealogy link between a lot and one of its components.
/// </summary>
/// <param name="Id">The link.</param>
/// <param name="LotId">The lot that was made.</param>
/// <param name="ComponentLotId">The component lot.</param>
public sealed record StockLotLinkDto(Guid Id, Guid LotId, Guid ComponentLotId);
