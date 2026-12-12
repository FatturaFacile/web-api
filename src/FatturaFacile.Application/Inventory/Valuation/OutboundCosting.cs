// <copyright file="OutboundCosting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// What an issue of stock cost (the legacy "OutboundCostingResult"): the quantity taken from the cost layers and its cost of goods sold.
/// </summary>
/// <param name="Method">The valuation method the issue was costed with.</param>
/// <param name="Quantity">The quantity taken from the cost layers.</param>
/// <param name="UnitCost">The average cost of a unit issued.</param>
/// <param name="CogsAmount">The cost of goods sold of the issue.</param>
public sealed record OutboundCosting(string Method, decimal Quantity, decimal UnitCost, decimal CogsAmount);
