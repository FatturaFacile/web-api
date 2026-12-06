// <copyright file="DraftDeliveryNoteLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// A line of a draft delivery note as requested by the caller: an order line and the quantity to ship (Laravel
/// "CreateDeliveryNoteRequest" "items"). The batch and serial numbers of the request are not carried: lot and serial
/// traceability belongs to the inventory module, which is not ported yet.
/// </summary>
/// <param name="SalesOrderItemId">The order line to ship.</param>
/// <param name="Quantity">The quantity to ship, within the open quantity of the line.</param>
public sealed record DraftDeliveryNoteLine(Guid? SalesOrderItemId, decimal? Quantity);
