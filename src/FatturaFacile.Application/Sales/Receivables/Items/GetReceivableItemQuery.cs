// <copyright file="GetReceivableItemQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Reads one receivable item with its allocations.
/// </summary>
/// <param name="ItemId">The item.</param>
public sealed record GetReceivableItemQuery(Guid ItemId) : IQuery<ReceivableItemDto>;
