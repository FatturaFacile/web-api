// <copyright file="GetAdrUnCatalogEntryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Reads one catalogue entry.</summary>
/// <param name="Id">The Id.</param>
public sealed record GetAdrUnCatalogEntryQuery(Guid Id) : IQuery<AdrUnCatalogEntryDto>;
