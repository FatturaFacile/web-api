// <copyright file="ListOrderConfirmationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Lists the supplier confirmations of a purchase order with their lines, the latest first.
/// </summary>
/// <param name="Id">The order.</param>
public sealed record ListOrderConfirmationsQuery(Guid Id) : IQuery<IReadOnlyList<PurchaseOrderConfirmationDto>>;
