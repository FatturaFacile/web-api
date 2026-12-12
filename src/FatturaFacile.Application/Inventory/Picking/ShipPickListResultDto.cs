// <copyright file="ShipPickListResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// The result of shipping a pick list (Laravel "OutboundController::ship").
/// </summary>
/// <param name="PickListId">The pick list.</param>
/// <param name="Status">The status of the list, "shipped".</param>
/// <param name="DeliveryNoteId">The delivery note that was issued.</param>
/// <param name="DdtNumber">The number of the delivery note.</param>
/// <param name="SalesOrderId">The sales order.</param>
/// <param name="Lines">What was delivered, by order line.</param>
public sealed record ShipPickListResultDto(Guid PickListId, string Status, Guid DeliveryNoteId, string DdtNumber, Guid SalesOrderId, IReadOnlyList<ShippedLineDto> Lines);
