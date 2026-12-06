// <copyright file="DiscountPolicyRuleInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Pricing;

/// <summary>
/// A rule of a discount policy as a request sends it.
/// </summary>
/// <param name="ProductId">The product the rule targets (must exist).</param>
/// <param name="CustomerGroupId">The customer group the rule targets (customer groups are not ported, so a value is refused).</param>
/// <param name="ContactId">The customer the rule targets (must exist).</param>
/// <param name="MinThreshold">The line quantity the rule needs (0 or more, two decimals); 0 when missing.</param>
/// <param name="DiscountPercent">The percentage the rule adds (0 to 100, two decimals); 0 when missing.</param>
/// <param name="DiscountFixedAmount">The amount per unit the rule adds (0 or more, two decimals); 0 when missing.</param>
public sealed record DiscountPolicyRuleInput(
    Guid? ProductId,
    Guid? CustomerGroupId,
    Guid? ContactId,
    decimal? MinThreshold,
    decimal? DiscountPercent,
    decimal? DiscountFixedAmount);
