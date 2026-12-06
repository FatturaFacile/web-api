// <copyright file="CloseProcurementOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.PurchaseOrders;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Closes a purchase order: nothing more will be received against it.
/// </summary>
/// <param name="Id">The order.</param>
public sealed record CloseProcurementOrderCommand(Guid Id) : ICommand<PurchaseOrderDto>, ITransactionalRequest;
