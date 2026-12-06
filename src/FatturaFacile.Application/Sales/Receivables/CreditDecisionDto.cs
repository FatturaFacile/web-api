// <copyright file="CreditDecisionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The verdict of the credit policy for a new document (Laravel "CreditDecision::toArray").
/// </summary>
/// <param name="Outcome">"ok", "warning" or "block".</param>
/// <param name="Breaches">The breached rules ("over_limit", "overdue_days", "credit_hold").</param>
/// <param name="Reason">The text that explains the breaches.</param>
/// <param name="Exposure">The projected exposure.</param>
/// <param name="Limit">The granted limit.</param>
/// <param name="Overridden">Whether an override lifted the block.</param>
/// <param name="ReactionPolicy">The reaction policy that applied.</param>
public sealed record CreditDecisionDto(
    string Outcome,
    IReadOnlyList<string> Breaches,
    string? Reason,
    [property: FixedScaleDecimal(2)] decimal Exposure,
    [property: FixedScaleDecimal(2)] decimal Limit,
    bool Overridden,
    string? ReactionPolicy);
