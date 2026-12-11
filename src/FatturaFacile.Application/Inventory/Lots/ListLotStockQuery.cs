// <copyright file="ListLotStockQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Lists the stock by batch: the quantity of every lot per warehouse.
/// </summary>
/// <param name="StockItemId">The item filter.</param>
/// <param name="StockItemRequested">Whether the client sent the item filter.</param>
/// <param name="WarehouseId">The warehouse filter.</param>
/// <param name="WarehouseRequested">Whether the client sent the warehouse filter.</param>
/// <param name="CertificationReference">The certification reference filter.</param>
public sealed record ListLotStockQuery(Guid? StockItemId, bool StockItemRequested, Guid? WarehouseId, bool WarehouseRequested, string? CertificationReference)
    : IQuery<IReadOnlyList<LotStockRowDto>>;
