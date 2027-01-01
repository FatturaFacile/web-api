// <copyright file="ConsignmentReplenishResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// The document of a restock.
/// </summary>
/// <param name="DeliveryNoteId">The delivery note of an outbound restock.</param>
/// <param name="PurchaseOrderId">The purchase order of an inbound restock.</param>
public sealed record ConsignmentReplenishResultDto(Guid? DeliveryNoteId, Guid? PurchaseOrderId);
