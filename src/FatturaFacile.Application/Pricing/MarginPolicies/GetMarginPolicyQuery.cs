// <copyright file="GetMarginPolicyQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Pricing.MarginPolicies;

/// <summary>
/// Gets a margin policy ("GET /api/v1/pricing/margin-policies/{id}").
/// </summary>
/// <param name="Id">The policy.</param>
public sealed record GetMarginPolicyQuery(Guid Id) : IQuery<MarginPolicyDto>;
