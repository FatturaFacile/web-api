// <copyright file="ListBillingRunsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.BillingRuns;

/// <summary>
/// Lists the billing runs of the company, latest first.
/// </summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListBillingRunsQuery(GridRequest Grid) : IQuery<GridResult<BillingRunDto>>;
