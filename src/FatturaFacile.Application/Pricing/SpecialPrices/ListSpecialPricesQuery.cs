// <copyright file="ListSpecialPricesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Pricing.SpecialPrices;

/// <summary>
/// Lists the customer special prices as a grid page, newest first ("GET /api/v1/pricing/special-prices").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="CustomerId">The customer to keep, or <see langword="null"/>.</param>
/// <param name="ProductId">The product to keep, or <see langword="null"/>.</param>
/// <param name="Currency">The currency to keep, or <see langword="null"/>.</param>
public sealed record ListSpecialPricesQuery(GridRequest Grid, Guid? CustomerId, Guid? ProductId, string? Currency)
    : IQuery<GridResult<CustomerSpecialPriceDto>>;
