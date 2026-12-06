// <copyright file="GetDiscountPolicyQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Pricing;

/// <summary>
/// Gets a discount policy with its rules ("GET /api/v1/sales/discount-policies/{id}").
/// </summary>
/// <param name="Id">The policy identifier.</param>
public sealed record GetDiscountPolicyQuery(Guid Id) : IQuery<DiscountPolicyDto>;
