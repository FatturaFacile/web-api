// <copyright file="GetRebatePromotionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Promotions;

/// <summary>
/// Gets a promotion ("GET /api/v1/rebates/promotions/{id}").
/// </summary>
/// <param name="PromotionId">The promotion.</param>
public sealed record GetRebatePromotionQuery(Guid PromotionId) : IQuery<RebatePromotionDto>;
