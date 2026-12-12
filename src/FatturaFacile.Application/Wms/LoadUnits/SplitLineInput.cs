// <copyright file="SplitLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// A quantity to split off a unit.
/// </summary>
/// <param name="StockItemId">The stock item.</param>
/// <param name="LotId">The lot.</param>
/// <param name="Quantity">The quantity.</param>
public sealed record SplitLineInput(Optional<Guid?> StockItemId, Optional<Guid?> LotId, Optional<decimal?> Quantity);
