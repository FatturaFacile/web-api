// <copyright file="ReopenProcurementOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.PurchaseOrders;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Reopens a closed purchase order.
/// </summary>
/// <param name="Id">The order.</param>
public sealed record ReopenProcurementOrderCommand(Guid Id) : ICommand<PurchaseOrderDto>, ITransactionalRequest;
