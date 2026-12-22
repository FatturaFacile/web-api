// <copyright file="ListGelatoOrdersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArtisanalGelato.Orders;

/// <summary>
/// Lists gelato pre-orders ordered by pickup time, optionally filtered by status.
/// </summary>
/// <param name="Status">Optional order status filter.</param>
public sealed record ListGelatoOrdersQuery(string? Status) : IQuery<IReadOnlyList<GelatoOrderDto>>;
