// <copyright file="SendProcurementOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Marks an approved purchase order as sent to the supplier.
/// </summary>
/// <param name="Id">The order.</param>
public sealed record SendProcurementOrderCommand(Guid Id) : ICommand<PurchaseOrderDto>, ITransactionalRequest;
