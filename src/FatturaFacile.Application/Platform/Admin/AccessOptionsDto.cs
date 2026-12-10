// <copyright file="AccessOptionsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// What a platform administrator can configure for a member: roles, modules and access levels.
/// </summary>
public sealed class AccessOptionsDto
{
    /// <summary>
    /// Gets the assignable roles.
    /// </summary>
    public IReadOnlyList<string> Roles { get; init; } = [];

    /// <summary>
    /// Gets the modules whose access can be configured per member.
    /// </summary>
    public IReadOnlyList<string> Modules { get; init; } = [];

    /// <summary>
    /// Gets the access levels.
    /// </summary>
    public IReadOnlyList<string> Levels { get; init; } = [];
}
