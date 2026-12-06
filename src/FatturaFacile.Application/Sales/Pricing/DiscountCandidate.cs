// <copyright file="DiscountCandidate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Pricing;

/// <summary>
/// A discount policy that may apply to a line, with its rules.
/// </summary>
/// <param name="Policy">The policy.</param>
/// <param name="Rules">The rules of the policy.</param>
public sealed record DiscountCandidate(DiscountPolicy Policy, IReadOnlyList<DiscountPolicyRule> Rules);
