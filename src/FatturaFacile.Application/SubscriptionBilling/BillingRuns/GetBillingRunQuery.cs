// <copyright file="GetBillingRunQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.BillingRuns;

/// <summary>
/// Gets a billing run with its outcome and errors.
/// </summary>
/// <param name="BillingRunId">The billing run.</param>
public sealed record GetBillingRunQuery(Guid BillingRunId) : IQuery<BillingRunDto>;
