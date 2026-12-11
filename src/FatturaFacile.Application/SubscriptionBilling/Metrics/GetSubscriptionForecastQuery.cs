// <copyright file="GetSubscriptionForecastQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Metrics;

/// <summary>
/// Gets the net amounts the live subscriptions will invoice in the coming months at their current prices.
/// </summary>
/// <param name="Months">The months, from 1 to 36 (12 when omitted).</param>
public sealed record GetSubscriptionForecastQuery(int? Months) : IQuery<SubscriptionForecastDto>;
