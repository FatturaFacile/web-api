// <copyright file="GetPayableItemQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Gets one supplier open item with its dispute and block history.
/// </summary>
/// <param name="ItemId">The item.</param>
public sealed record GetPayableItemQuery(Guid ItemId) : IQuery<PayableItemDto>;
