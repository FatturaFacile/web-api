// <copyright file="GetStockSerialQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Gets one serial number (the legacy "StockSerialController::show").
/// </summary>
/// <param name="Id">The serial number record.</param>
public sealed record GetStockSerialQuery(Guid Id) : IQuery<StockSerialDto>;
