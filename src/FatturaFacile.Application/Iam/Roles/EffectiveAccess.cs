// <copyright file="EffectiveAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>What a member holds in a company.</summary>
/// <param name="Permissions">The permissions.</param>
/// <param name="AbacRules">The attribute-based rules.</param>
/// <param name="FieldPolicies">The field policies.</param>
public sealed record EffectiveAccess(IReadOnlyList<string> Permissions, IReadOnlyList<RoleAbacRuleDto> AbacRules, IReadOnlyList<RoleFieldPolicyDto> FieldPolicies);
