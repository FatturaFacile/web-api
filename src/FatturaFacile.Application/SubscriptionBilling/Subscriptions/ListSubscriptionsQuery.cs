// <copyright file="ListSubscriptionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Lists the subscriptions of the company, newest first.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Search">A text found in the number, the name, the plan name or the customer name.</param>
/// <param name="Status">The status to keep.</param>
/// <param name="CustomerId">The customer to keep.</param>
public sealed record ListSubscriptionsQuery(GridRequest Grid, string? Search, string? Status, Guid? CustomerId) : IQuery<GridResult<SubscriptionDto>>;
