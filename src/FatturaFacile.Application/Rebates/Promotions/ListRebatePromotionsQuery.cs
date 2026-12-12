// <copyright file="ListRebatePromotionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Promotions;

/// <summary>
/// Lists the promotions, the latest start first ("GET /api/v1/rebates/promotions").
/// </summary>
/// <param name="Grid">The grid request: paging, sorting and the "grid_values" mode.</param>
/// <param name="State">The state to keep (active, scheduled, expired or inactive), evaluated on <paramref name="On"/>.</param>
/// <param name="On">The day the states are evaluated on, "yyyy-MM-dd"; today when not sent.</param>
/// <param name="ProductId">The product to keep, as sent.</param>
/// <param name="ContactId">The customer to keep, as sent.</param>
public sealed record ListRebatePromotionsQuery(GridRequest Grid, string? State, string? On, string? ProductId, string? ContactId) : IQuery<GridResult<RebatePromotionDto>>;
