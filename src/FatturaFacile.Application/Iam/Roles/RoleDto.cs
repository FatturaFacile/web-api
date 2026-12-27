// <copyright file="RoleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>A role with the parts the request asked for.</summary>
public sealed record RoleDto
{
    /// <summary>Gets the identifier.</summary>
    public required Guid Id { get; init; }

    /// <summary>Gets the key.</summary>
    public required string Key { get; init; }

    /// <summary>Gets the name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets a value indicating whether the role is built in.</summary>
    public bool IsSystem { get; init; }

    /// <summary>Gets the permissions, when requested.</summary>
    public IReadOnlyList<string>? Permissions { get; init; }

    /// <summary>Gets the attribute-based rules, when requested.</summary>
    public IReadOnlyList<RoleAbacRuleDto>? AbacRules { get; init; }

    /// <summary>Gets the field policies, when requested.</summary>
    public IReadOnlyList<RoleFieldPolicyDto>? FieldPolicies { get; init; }

    /// <summary>Gets the time of the last change.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets the entity tag of the role.</summary>
    [JsonIgnore]
    public string Version => RoleVersion.Of(UpdatedAt);
}
