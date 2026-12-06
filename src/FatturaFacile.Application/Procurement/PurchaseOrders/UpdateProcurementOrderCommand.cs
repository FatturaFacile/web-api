// <copyright file="UpdateProcurementOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Changes the fields that were sent of a draft purchase order (given lines replace the current ones).
/// </summary>
/// <param name="Id">The order.</param>
/// <param name="Input">The request fields.</param>
public sealed record UpdateProcurementOrderCommand(Guid Id, PurchaseOrderInput Input) : ICommand<PurchaseOrderDto>, ITransactionalRequest;
