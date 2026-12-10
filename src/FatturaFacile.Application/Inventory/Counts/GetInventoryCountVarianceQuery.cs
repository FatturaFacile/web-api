// <copyright file="GetInventoryCountVarianceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Gets the reconciliation view of a count (owner, admin or finance approver only).
/// </summary>
/// <param name="Id">The session.</param>
public sealed record GetInventoryCountVarianceQuery(Guid Id) : IQuery<InventoryCountVarianceDto>;
