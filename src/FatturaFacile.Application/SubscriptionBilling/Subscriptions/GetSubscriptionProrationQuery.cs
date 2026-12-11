// <copyright file="GetSubscriptionProrationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Gets what a plan or quantity change would invoice (positive) or credit (negative) for the rest of the billed period, without applying
/// it.
/// </summary>
/// <param name="SubscriptionId">The subscription.</param>
/// <param name="NewPlanId">The plan after the change, or <see langword="null"/> to keep the plan.</param>
/// <param name="Quantity">The quantity after the change, or <see langword="null"/> to keep it.</param>
/// <param name="EffectiveDate">The day the change takes effect, or <see langword="null"/> for today.</param>
public sealed record GetSubscriptionProrationQuery(Guid SubscriptionId, Guid? NewPlanId, decimal? Quantity, DateOnly? EffectiveDate) : IQuery<ProrationDto>;
