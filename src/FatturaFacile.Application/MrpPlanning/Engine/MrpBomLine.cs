// <copyright file="MrpBomLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MrpPlanning.Engine;

/// <summary>A component of an item with phantoms collapsed: linear in the parent quantity.</summary>
/// <param name="ChildItemId">The component.</param>
/// <param name="QuantityPer">The quantity per parent unit, scrap and yield included.</param>
/// <param name="FixedQuantity">The fixed scrap of an order.</param>
public sealed record MrpBomLine(
    Guid ChildItemId,
    decimal QuantityPer,
    decimal FixedQuantity)
{
    /// <summary>The component quantity of a parent order.</summary>
    /// <param name="quantity">The parent quantity.</param>
    /// <returns>The required quantity.</returns>
    public decimal RequiredFor(decimal quantity) => LotSizing.Quantity((quantity * QuantityPer) + FixedQuantity);
}
