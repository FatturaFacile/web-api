// <copyright file="ListSubscriptionPlansQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Plans;

/// <summary>
/// Lists the plans of the company by name, with their tiers and features.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Interval">The billing interval to keep.</param>
/// <param name="IsActive">Keeps the available (true) or the withdrawn (false) plans; both when null.</param>
public sealed record ListSubscriptionPlansQuery(GridRequest Grid, string? Interval, bool? IsActive) : IQuery<GridResult<PlanDto>>;
