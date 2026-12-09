// <copyright file="ResolvedRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AgentCommissions.Rules;

/// <summary>
/// The outcome of the simulation of the rule precedence.
/// </summary>
/// <param name="Rule">The winning rule, or <see langword="null"/> when none matches.</param>
/// <param name="FallbackRate">The rate of the agent when no rule matches: the default rate of the profile, else the one of the sales representative, else "0".</param>
/// <param name="ZoneIds">The zones of the customer.</param>
public sealed record ResolvedRuleDto(RuleDto? Rule, string? FallbackRate, IReadOnlyList<Guid> ZoneIds);
