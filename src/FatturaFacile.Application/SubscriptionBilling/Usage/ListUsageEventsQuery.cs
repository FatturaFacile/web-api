// <copyright file="ListUsageEventsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Usage;

/// <summary>
/// Lists the usage records of the company, latest first.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="SubscriptionId">The subscription to keep.</param>
/// <param name="MetricCode">The metric to keep.</param>
public sealed record ListUsageEventsQuery(GridRequest Grid, Guid? SubscriptionId, string? MetricCode) : IQuery<GridResult<UsageEventDto>>;
