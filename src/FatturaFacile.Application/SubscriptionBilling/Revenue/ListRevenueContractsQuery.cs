// <copyright file="ListRevenueContractsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Revenue;

/// <summary>
/// Lists the revenue contracts of the company, latest inception first.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status to keep.</param>
public sealed record ListRevenueContractsQuery(GridRequest Grid, string? Status) : IQuery<GridResult<RevenueContractDto>>;
