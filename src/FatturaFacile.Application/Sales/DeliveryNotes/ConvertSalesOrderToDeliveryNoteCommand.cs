// <copyright file="ConvertSalesOrderToDeliveryNoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// Ships a sales order: creates and issues a delivery note with the requested quantities or with every open quantity
/// ("POST /api/v1/sales/orders/{id}/delivery-notes").
/// </summary>
/// <param name="Id">The order to ship.</param>
/// <param name="Lines">The quantities to ship by order line identifier; every open quantity when empty or missing.</param>
/// <param name="Transport">The transport data.</param>
public sealed record ConvertSalesOrderToDeliveryNoteCommand(Guid Id, IReadOnlyDictionary<string, decimal>? Lines, DeliveryNoteTransport Transport) : ICommand<DeliveryNoteDto>, ITransactionalRequest;
