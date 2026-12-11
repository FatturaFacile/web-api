// <copyright file="LotTraceDeliveryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// A delivery note that shipped a lot (the delivery note lines do not carry a batch number yet, so the list of a lot is always
/// empty).
/// </summary>
/// <param name="DeliveryNoteId">The delivery note.</param>
/// <param name="DdtNumber">The number of the delivery note.</param>
/// <param name="ContactId">The customer.</param>
/// <param name="Date">The date of the delivery note.</param>
/// <param name="Quantity">The quantity shipped.</param>
public sealed record LotTraceDeliveryDto(Guid DeliveryNoteId, string DdtNumber, Guid ContactId, DateOnly Date, decimal Quantity);
