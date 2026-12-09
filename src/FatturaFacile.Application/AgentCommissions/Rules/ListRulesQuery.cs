// <copyright file="ListRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Rules;

/// <summary>
/// Lists the commission rules by priority and name.
/// </summary>
/// <param name="AgentProfileId">Only the rules of this agent profile; a blank value is ignored.</param>
public sealed record ListRulesQuery(string? AgentProfileId) : IRequest<IReadOnlyList<RuleDto>>;
