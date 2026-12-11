// <copyright file="ListSubscriptionDunningQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Dunning;

/// <summary>
/// Lists the dunning cases of a subscription, open and closed, latest first.
/// </summary>
/// <param name="SubscriptionId">The subscription.</param>
public sealed record ListSubscriptionDunningQuery(Guid SubscriptionId) : IQuery<IReadOnlyList<DunningRecordDto>>;
