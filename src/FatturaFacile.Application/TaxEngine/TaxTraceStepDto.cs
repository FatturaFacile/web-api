// <copyright file="TaxTraceStepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>A rule looked at by the decision matrix.</summary>
/// <param name="RuleId">The rule.</param>
/// <param name="RuleKey">The key.</param>
/// <param name="Priority">The order.</param>
/// <param name="RuleName">The name.</param>
/// <param name="Matched">Whether every criterion holds.</param>
/// <param name="Criteria">The criteria.</param>
public sealed record TaxTraceStepDto(
    Guid RuleId,
    string RuleKey,
    int Priority,
    string RuleName,
    bool Matched,
    IReadOnlyList<TaxTraceCriterionDto> Criteria);
