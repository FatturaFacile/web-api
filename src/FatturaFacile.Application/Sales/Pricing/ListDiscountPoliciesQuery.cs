// <copyright file="ListDiscountPoliciesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Pricing;

/// <summary>
/// Lists the discount policies of the tenant by priority, then by code, with their rules
/// ("GET /api/v1/sales/discount-policies", not paged).
/// </summary>
public sealed record ListDiscountPoliciesQuery : IQuery<IReadOnlyList<DiscountPolicyDto>>;
