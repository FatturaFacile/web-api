// <copyright file="ListRmaSourcesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Lists the documents a customer can return goods against ("GET /api/v1/returns/sources").
/// </summary>
/// <param name="ContactId">The customer.</param>
public sealed record ListRmaSourcesQuery(string? ContactId) : IQuery<IReadOnlyList<RmaSourceDto>>;
