// <copyright file="CreditLimitDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// A credit limit of a customer (Laravel "CustomerCreditLimitResource"; the amounts are strings with two decimals).
/// </summary>
/// <param name="Id">The limit identifier.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="Currency">The currency of the amounts.</param>
/// <param name="GrantedLimit">The granted limit.</param>
/// <param name="InsuredLimit">The insured limit.</param>
/// <param name="InsuredCover">The part of the insured limit the policy covers.</param>
/// <param name="InsurerName">The insurer.</param>
/// <param name="PolicyNumber">The policy number.</param>
/// <param name="CoveragePercentage">The covered percentage of the insured limit.</param>
/// <param name="MaxOverdueDays">The days of delay that breach the limit.</param>
/// <param name="OverdueToleranceAmount">The tolerated overdue amount.</param>
/// <param name="ReactionPolicy">The reaction to a breach.</param>
/// <param name="ValidFrom">The first day of validity.</param>
/// <param name="ValidTo">The last day of validity.</param>
/// <param name="IsActive">Whether the limit is active.</param>
/// <param name="Notes">The notes.</param>
public sealed record CreditLimitDto(
    Guid Id,
    Guid CustomerId,
    string Currency,
    [property: FixedScaleDecimal(2)] decimal GrantedLimit,
    [property: FixedScaleDecimal(2)] decimal InsuredLimit,
    [property: FixedScaleDecimal(2)] decimal InsuredCover,
    string? InsurerName,
    string? PolicyNumber,
    [property: FixedScaleDecimal(2)] decimal CoveragePercentage,
    int? MaxOverdueDays,
    [property: FixedScaleDecimal(2)] decimal OverdueToleranceAmount,
    string ReactionPolicy,
    DateOnly ValidFrom,
    DateOnly? ValidTo,
    bool IsActive,
    string? Notes);
