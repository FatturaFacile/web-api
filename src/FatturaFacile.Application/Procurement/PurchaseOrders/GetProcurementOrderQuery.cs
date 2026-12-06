// <copyright file="GetProcurementOrderQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Gets a purchase order with its supplier, lines and the requisition lines converted into it.
/// </summary>
/// <param name="Id">The order.</param>
public sealed record GetProcurementOrderQuery(Guid Id) : IQuery<PurchaseOrderDto>;
