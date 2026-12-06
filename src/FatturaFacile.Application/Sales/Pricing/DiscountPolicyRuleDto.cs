// <copyright file="DiscountPolicyRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Pricing;

/// <summary>
/// A rule of a discount policy, as the sales API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="ProductId">The product the rule targets.</param>
/// <param name="CustomerGroupId">The customer group the rule targets.</param>
/// <param name="ContactId">The customer the rule targets.</param>
/// <param name="MinThreshold">The line quantity the rule needs.</param>
/// <param name="DiscountPercent">The percentage the rule adds.</param>
/// <param name="DiscountFixedAmount">The amount per unit the rule adds.</param>
public sealed record DiscountPolicyRuleDto(
    Guid Id,
    Guid? ProductId,
    Guid? CustomerGroupId,
    Guid? ContactId,
    decimal MinThreshold,
    decimal DiscountPercent,
    decimal DiscountFixedAmount);
