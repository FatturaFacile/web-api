// <copyright file="InvoiceDeliveryNoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Invoices a delivery note, once ("POST /api/v1/sales/delivery-notes/{id}/invoice").
/// </summary>
/// <param name="NoteId">The delivery note identifier.</param>
public sealed record InvoiceDeliveryNoteCommand(Guid NoteId) : ICommand<InvoiceDto>, ITransactionalRequest;
