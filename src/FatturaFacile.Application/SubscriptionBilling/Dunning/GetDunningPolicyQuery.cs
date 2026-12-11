// <copyright file="GetDunningPolicyQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Dunning;

/// <summary>
/// Gets the dunning policy of the company: the saved default policy, or the built-in days while none is saved.
/// </summary>
public sealed record GetDunningPolicyQuery : IQuery<DunningPolicyDto>;
