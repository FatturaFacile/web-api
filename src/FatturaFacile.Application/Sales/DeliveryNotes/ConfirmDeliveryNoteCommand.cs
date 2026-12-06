// <copyright file="ConfirmDeliveryNoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// Records that the customer received the goods of a dispatched delivery note ("POST /api/v1/invoicing/delivery-notes/{id}/confirm",
/// Laravel "DeliveryFulfillmentService::confirmDelivery").
/// </summary>
/// <param name="Id">The delivery note to confirm.</param>
public sealed record ConfirmDeliveryNoteCommand(Guid Id) : ICommand<DeliveryNoteDto>, ITransactionalRequest;
