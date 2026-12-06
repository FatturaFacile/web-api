// <copyright file="GetPriceListQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Catalog.PriceLists;

/// <summary>
/// Gets a price list with its items ("GET /api/v1/catalog/price-lists/{id}").
/// </summary>
/// <param name="Id">The price list identifier.</param>
public sealed record GetPriceListQuery(Guid Id) : IQuery<PriceListDto>;
