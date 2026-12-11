// <copyright file="ListIndexationAdjustmentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Indexation;

/// <summary>
/// Lists the price adjustments applied to the subscriptions, latest effective day first, up to 200.
/// </summary>
/// <param name="SubscriptionId">The subscription to keep.</param>
public sealed record ListIndexationAdjustmentsQuery(Guid? SubscriptionId) : IQuery<IReadOnlyList<IndexationAdjustmentDto>>;
