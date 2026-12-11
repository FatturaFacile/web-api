// <copyright file="GetSubscriptionPlanQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Plans;

/// <summary>
/// Gets a plan of the company with its tiers and features.
/// </summary>
/// <param name="PlanId">The plan.</param>
public sealed record GetSubscriptionPlanQuery(Guid PlanId) : IQuery<PlanDto>;
