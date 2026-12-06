// <copyright file="DispatchDeliveryNoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// Dispatches a draft delivery note, because the goods leave: the note is issued and its shipping status becomes
/// dispatched ("POST /api/v1/invoicing/delivery-notes/{id}/dispatch", Laravel "DeliveryFulfillmentService::dispatchDelivery").
/// </summary>
/// <param name="Id">The delivery note to dispatch.</param>
public sealed record DispatchDeliveryNoteCommand(Guid Id) : ICommand<DeliveryNoteDto>, ITransactionalRequest;
