// <copyright file="CreateProcurementOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Creates a draft purchase order with its lines for an active supplier.
/// </summary>
/// <param name="Input">The request fields.</param>
public sealed record CreateProcurementOrderCommand(PurchaseOrderInput Input) : ICommand<PurchaseOrderDto>, ITransactionalRequest;
