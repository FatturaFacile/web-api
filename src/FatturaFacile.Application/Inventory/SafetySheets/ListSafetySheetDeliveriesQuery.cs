// <copyright file="ListSafetySheetDeliveriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.SafetySheets;

/// <summary>
/// Lists what was sent with a delivery note (the legacy "SafetyDataSheetController::deliveries").
/// </summary>
/// <param name="DeliveryNoteId">The delivery note.</param>
public sealed record ListSafetySheetDeliveriesQuery(Guid DeliveryNoteId) : IQuery<IReadOnlyList<SafetyDataSheetDeliveryDto>>;
