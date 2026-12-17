// <copyright file="ListOrderEntriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>Lists the work in progress entries of an order, oldest first.</summary>
/// <param name="OrderId">The order.</param>
/// <param name="EntryType">The type filter.</param>
public sealed record ListOrderEntriesQuery(Guid OrderId, string? EntryType) : IQuery<IReadOnlyList<LedgerEntryDto>>;
