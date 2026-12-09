// <copyright file="ResolveRuleQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Rules;

/// <summary>
/// Simulates the rule precedence: which rule would win for an agent, a customer, a product category and a day.
/// </summary>
/// <param name="AgentProfileId">The agent profile.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="ProductCategoryId">The product category.</param>
/// <param name="Date">The day, as "yyyy-MM-dd"; today when blank.</param>
public sealed record ResolveRuleQuery(string? AgentProfileId, string? CustomerId, string? ProductCategoryId, string? Date)
    : IRequest<ResolvedRuleDto>;
