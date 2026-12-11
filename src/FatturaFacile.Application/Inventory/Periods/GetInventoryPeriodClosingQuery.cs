// <copyright file="GetInventoryPeriodClosingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Periods;

/// <summary>
/// Gets an inventory closing with its valuation lines.
/// </summary>
/// <param name="Id">The closing.</param>
public sealed record GetInventoryPeriodClosingQuery(Guid Id) : IQuery<InventoryPeriodClosingDto>;
