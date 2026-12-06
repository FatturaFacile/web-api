// <copyright file="GetPurchaseReturnQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Gets a purchase return with its lines.
/// </summary>
/// <param name="Id">The return.</param>
public sealed record GetPurchaseReturnQuery(Guid Id) : IQuery<PurchaseReturnDto>;
