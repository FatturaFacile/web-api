// <copyright file="DiscountPolicyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Pricing;

/// <summary>
/// A discount policy with its rules, as the sales API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="DiscountType">The kind of the header discount ("percentage" or "fixed_amount").</param>
/// <param name="Value">The header discount.</param>
/// <param name="MinOrderAmount">The minimum order amount the policy needs.</param>
/// <param name="MinQuantity">The minimum line quantity the policy needs.</param>
/// <param name="ValidFrom">The first day of validity.</param>
/// <param name="ValidTo">The last day of validity.</param>
/// <param name="IsActive">Whether the policy can apply.</param>
/// <param name="Priority">The priority (the lower number applies first).</param>
/// <param name="IsStackable">Whether other policies can apply together with this one.</param>
/// <param name="AutoApply">Whether the policy applies without being named on a document.</param>
/// <param name="ContactId">The only customer the policy is open to.</param>
/// <param name="Rules">The rules of the policy.</param>
public sealed record DiscountPolicyDto(
    Guid Id,
    string Code,
    string Name,
    string DiscountType,
    decimal Value,
    decimal MinOrderAmount,
    decimal MinQuantity,
    DateOnly? ValidFrom,
    DateOnly? ValidTo,
    bool IsActive,
    int Priority,
    bool IsStackable,
    bool AutoApply,
    Guid? ContactId,
    IReadOnlyList<DiscountPolicyRuleDto> Rules);
