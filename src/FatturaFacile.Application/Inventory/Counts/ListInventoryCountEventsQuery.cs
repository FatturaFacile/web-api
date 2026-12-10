// <copyright file="ListInventoryCountEventsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Lists the audit trail of a count (owner, admin or finance approver only), oldest first.
/// </summary>
/// <param name="Id">The session.</param>
public sealed record ListInventoryCountEventsQuery(Guid Id) : IQuery<IReadOnlyList<InventoryCountEventDto>>;
