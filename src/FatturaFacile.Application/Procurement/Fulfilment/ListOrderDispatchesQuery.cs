// <copyright file="ListOrderDispatchesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Lists the transmissions of a purchase order, the latest first.
/// </summary>
/// <param name="Id">The order.</param>
public sealed record ListOrderDispatchesQuery(Guid Id) : IQuery<IReadOnlyList<PurchaseOrderDispatchDto>>;
