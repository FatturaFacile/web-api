// <copyright file="GetSubscriptionMetricsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Metrics;

/// <summary>
/// Gets the MRR and ARR, the movements of the MRR in a window, the churn, the ARPA and the LTV of the subscriptions.
/// </summary>
/// <param name="AsOf">The last day of the window (today when omitted).</param>
/// <param name="WindowDays">The days of the window, from 1 to 366 (30 when omitted).</param>
public sealed record GetSubscriptionMetricsQuery(DateOnly? AsOf, int? WindowDays) : IQuery<SubscriptionMetricsDto>;
