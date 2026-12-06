// <copyright file="MatchStoreOrigin.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// What a stored matching run needs besides the result: the order, what started the run and where the reference came from.
/// </summary>
/// <param name="Order">The order the invoice was matched with, if any.</param>
/// <param name="Trigger">What started the run (see <see cref="FatturaFacile.Domain.Procurement.MatchTriggers"/>).</param>
/// <param name="Source">Where the order reference came from.</param>
/// <param name="Reference">The order reference.</param>
/// <param name="ActorId">Who ran the match.</param>
public sealed record MatchStoreOrigin(PurchaseOrder? Order, string Trigger, string Source, string? Reference, Guid? ActorId);
