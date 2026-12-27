// <copyright file="AbacRulesInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>The body of the attribute-based rules.</summary>
/// <param name="Rules">The rules that replace the current ones.</param>
public sealed record AbacRulesInput(IReadOnlyList<RoleAbacRuleDto>? Rules);
