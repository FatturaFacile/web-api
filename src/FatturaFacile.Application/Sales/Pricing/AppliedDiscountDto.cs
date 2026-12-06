// <copyright file="AppliedDiscountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Pricing;

/// <summary>
/// A discount policy that contributed to the price of a line.
/// </summary>
/// <param name="DiscountPolicyId">The policy.</param>
/// <param name="Code">The code of the policy.</param>
/// <param name="Name">The name of the policy.</param>
/// <param name="Priority">The priority of the policy.</param>
/// <param name="Percentage">The percentage the policy gave (two decimals).</param>
/// <param name="FixedAmountPerUnit">The amount per unit the policy gave (four decimals).</param>
/// <param name="Explicit">Whether the policy was named on the request (otherwise it applied by itself).</param>
public sealed record AppliedDiscountDto(
    Guid DiscountPolicyId,
    string Code,
    string Name,
    int Priority,
    decimal Percentage,
    decimal FixedAmountPerUnit,
    bool Explicit);
