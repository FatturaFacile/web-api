// <copyright file="RoleAbacRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>An attribute-based rule of a role.</summary>
/// <param name="Permission">The permission key.</param>
/// <param name="Effect">"allow" or "deny".</param>
/// <param name="Conditions">The conditions, all of which must match.</param>
public sealed record RoleAbacRuleDto(string Permission, string Effect, IReadOnlyList<AbacConditionDto> Conditions);
