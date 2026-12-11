// <copyright file="GetStockLotQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Reads a stock lot with its item, supplier, stock per bin and serial numbers.
/// </summary>
/// <param name="Id">The lot.</param>
public sealed record GetStockLotQuery(Guid Id) : IQuery<StockLotDto>;
