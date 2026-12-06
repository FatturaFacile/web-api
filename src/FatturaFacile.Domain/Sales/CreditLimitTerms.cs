// <copyright file="CreditLimitTerms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Receivables;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The editable terms of a <see cref="CreditLimit"/>.
/// </summary>
/// <param name="Currency">The currency of the amounts.</param>
/// <param name="GrantedLimit">The granted limit.</param>
/// <param name="InsuredLimit">The insured limit.</param>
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
public sealed record CreditLimitTerms(
    string Currency,
    decimal GrantedLimit,
    decimal InsuredLimit,
    string? InsurerName,
    string? PolicyNumber,
    decimal CoveragePercentage,
    int? MaxOverdueDays,
    decimal OverdueToleranceAmount,
    CreditReactionPolicy ReactionPolicy,
    DateOnly ValidFrom,
    DateOnly? ValidTo,
    bool IsActive,
    string? Notes);
