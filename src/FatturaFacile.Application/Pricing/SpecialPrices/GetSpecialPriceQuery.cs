// <copyright file="GetSpecialPriceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Pricing.SpecialPrices;

/// <summary>
/// Gets a customer special price ("GET /api/v1/pricing/special-prices/{id}").
/// </summary>
/// <param name="Id">The special price.</param>
public sealed record GetSpecialPriceQuery(Guid Id) : IQuery<CustomerSpecialPriceDto>;
