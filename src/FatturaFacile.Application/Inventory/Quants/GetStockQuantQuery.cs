// <copyright file="GetStockQuantQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Quants;

/// <summary>
/// Gets a stock record with its bin, item and lot (the legacy "StockQuantController::show").
/// </summary>
/// <param name="Id">The stock record.</param>
public sealed record GetStockQuantQuery(Guid Id) : IQuery<StockQuantDto>;
