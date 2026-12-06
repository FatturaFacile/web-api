// <copyright file="ListOverdueProcurementOrdersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Lists the open orders of the supplier whose delivery date passed with open lines, the longest delay first.
/// </summary>
public sealed record ListOverdueProcurementOrdersQuery : IQuery<IReadOnlyList<OverduePurchaseOrderDto>>;
