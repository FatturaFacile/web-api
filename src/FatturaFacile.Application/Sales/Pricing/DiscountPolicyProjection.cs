// <copyright file="DiscountPolicyProjection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Pricing;

/// <summary>
/// Builds the response of a discount policy with its rules.
/// </summary>
public static class DiscountPolicyProjection
{
    /// <summary>
    /// Maps a policy and its rules (kept in the order they were stored).
    /// </summary>
    /// <param name="mapper">The mapper.</param>
    /// <param name="policy">The policy.</param>
    /// <param name="rules">The rules of the policy.</param>
    /// <returns>The response.</returns>
    public static DiscountPolicyDto Assemble(IMapper mapper, DiscountPolicy policy, IEnumerable<DiscountPolicyRule> rules)
    {
        ArgumentNullException.ThrowIfNull(mapper);
        ArgumentNullException.ThrowIfNull(policy);
        ArgumentNullException.ThrowIfNull(rules);
        IReadOnlyList<DiscountPolicyRuleDto> mapped = [.. rules.OrderBy(r => r.CreatedAt).ThenBy(r => r.Id).Select(mapper.Map<DiscountPolicyRuleDto>)];
        return mapper.Map<DiscountPolicyDto>(policy) with { Rules = mapped };
    }
}
