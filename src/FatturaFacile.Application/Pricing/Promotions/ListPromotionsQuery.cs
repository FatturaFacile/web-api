// <copyright file="ListPromotionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Pricing.Promotions;

/// <summary>
/// Lists the promotions as a grid page, newest first ("GET /api/v1/pricing/promotions").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Type">The type to keep, or <see langword="null"/>.</param>
/// <param name="IsActive">The "is_active" filter as sent ("1", "true", "0" or "false"), or <see langword="null"/>; another value keeps nothing.</param>
public sealed record ListPromotionsQuery(GridRequest Grid, string? Type, string? IsActive) : IQuery<GridResult<PromotionDto>>;
