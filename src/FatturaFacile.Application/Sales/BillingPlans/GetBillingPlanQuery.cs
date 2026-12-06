// <copyright file="GetBillingPlanQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BillingPlans;

/// <summary>
/// Gets a billing plan with its items (Laravel "BillingPlanController@show").
/// </summary>
/// <param name="Id">The billing plan identifier.</param>
public sealed record GetBillingPlanQuery(Guid Id) : IQuery<BillingPlanDto>;
