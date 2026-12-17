// <copyright file="ProductionWipPosting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>A manual posting the manufacturing module applies to the order, the general ledger and, for a by-product, the stock.</summary>
/// <param name="OrderId">The order.</param>
/// <param name="EntryType">The entry type.</param>
/// <param name="Amount">The positive amount.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="ItemId">The recovered item.</param>
/// <param name="PostingDate">The posting date.</param>
/// <param name="Description">The description.</param>
public sealed record ProductionWipPosting(
    Guid OrderId,
    string EntryType,
    decimal Amount,
    decimal Quantity,
    Guid? ItemId,
    DateOnly PostingDate,
    string Description);
