// <copyright file="ListPriceListsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Catalog.PriceLists;

/// <summary>
/// Lists the price lists of the tenant by priority (highest first) then name, without their items
/// ("GET /api/v1/catalog/price-lists").
/// </summary>
public sealed record ListPriceListsQuery : IQuery<IReadOnlyList<PriceListDto>>;
