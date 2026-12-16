// <copyright file="SkippedRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>A rule that moves nothing.</summary>
/// <param name="RuleId">The rule.</param>
/// <param name="Reason">"empty_pool" or "no_driver_weight".</param>
public sealed record SkippedRuleDto(Guid RuleId, string Reason);
