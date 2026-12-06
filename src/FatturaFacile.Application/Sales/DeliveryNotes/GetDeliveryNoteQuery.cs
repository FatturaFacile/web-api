// <copyright file="GetDeliveryNoteQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// Gets a delivery note with its contact summary and its lines ("GET /api/v1/sales/delivery-notes/{id}").
/// </summary>
/// <param name="Id">The delivery note identifier.</param>
public sealed record GetDeliveryNoteQuery(Guid Id) : IQuery<DeliveryNoteDto>;
