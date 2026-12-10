// <copyright file="GetPromotionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Pricing.Promotions;

/// <summary>
/// Gets a promotion ("GET /api/v1/pricing/promotions/{id}").
/// </summary>
/// <param name="Id">The promotion.</param>
public sealed record GetPromotionQuery(Guid Id) : IQuery<PromotionDto>;
