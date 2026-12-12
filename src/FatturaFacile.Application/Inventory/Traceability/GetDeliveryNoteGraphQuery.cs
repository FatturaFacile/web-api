// <copyright file="GetDeliveryNoteGraphQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// Gets the genealogy graph that starts from a delivery note (the legacy "StockLotController::ddtGraph").
/// </summary>
/// <param name="Id">The delivery note.</param>
/// <param name="Direction">"both" walks both ways; anything else (the default) walks backward.</param>
public sealed record GetDeliveryNoteGraphQuery(Guid Id, string? Direction) : IQuery<LotGraphDto>;
