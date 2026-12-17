// <copyright file="ProductionOutputResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.ProductionOrders.Common;

/// <summary>What a receipt wrote in stock.</summary>
/// <param name="Movements">The stock movements.</param>
/// <param name="LotId">The output lot.</param>
/// <param name="SerialIds">The serial numbers created.</param>
public sealed record ProductionOutputResult(IReadOnlyList<StockMovement> Movements, Guid? LotId, IList<Guid> SerialIds);
