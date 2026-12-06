// <copyright file="CreateDraftDeliveryNoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// Creates a draft delivery note for an order ("POST /api/v1/invoicing/delivery-notes", Laravel "DeliveryNoteController::store"):
/// the order lines shipped, each within its open quantity, and the transport data of the DDT. The goods leave when the note
/// is dispatched.
/// </summary>
/// <param name="SalesOrderId">The order the note ships.</param>
/// <param name="Items">The lines to ship (at least one).</param>
/// <param name="Transport">The transport data.</param>
public sealed record CreateDraftDeliveryNoteCommand(Guid? SalesOrderId, IReadOnlyList<DraftDeliveryNoteLine>? Items, DeliveryNoteTransport Transport)
    : ICommand<DeliveryNoteDto>, ITransactionalRequest;
