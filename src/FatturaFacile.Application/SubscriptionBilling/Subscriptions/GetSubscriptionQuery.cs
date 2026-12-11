// <copyright file="GetSubscriptionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Gets a subscription of the company with its plan, lines and versions.
/// </summary>
/// <param name="SubscriptionId">The subscription.</param>
public sealed record GetSubscriptionQuery(Guid SubscriptionId) : IQuery<SubscriptionDto>;
