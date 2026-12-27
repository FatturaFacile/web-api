// <copyright file="ListGovSodRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>The segregation of duties rules by code.</summary>
/// <param name="Severity">The severity.</param>
/// <param name="IsActive">"1", "0", "true" or "false"; empty for all.</param>
public sealed record ListGovSodRulesQuery(string? Severity, string? IsActive)
    : IRequest<IReadOnlyList<GovSodRuleDto>>;
