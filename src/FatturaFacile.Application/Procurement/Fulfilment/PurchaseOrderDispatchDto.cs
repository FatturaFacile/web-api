// <copyright file="PurchaseOrderDispatchDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// A transmission of a purchase order to the supplier as the dispatch resource of the procurement module shows it.
/// </summary>
/// <param name="Id">The transmission.</param>
/// <param name="PurchaseOrderId">The order.</param>
/// <param name="Channel">The channel.</param>
/// <param name="Status">The status.</param>
/// <param name="Recipient">The recipient.</param>
/// <param name="MessageReference">The reference of the message.</param>
/// <param name="DispatchedBy">The user who dispatched the order.</param>
/// <param name="Metadata">The facts of the transmission (an object), or <see langword="null"/>.</param>
/// <param name="DispatchedAt">The moment of the transmission.</param>
public sealed record PurchaseOrderDispatchDto(
    Guid Id,
    Guid PurchaseOrderId,
    string Channel,
    string Status,
    string? Recipient,
    string MessageReference,
    Guid? DispatchedBy,
    JsonElement? Metadata,
    DateTime DispatchedAt);
