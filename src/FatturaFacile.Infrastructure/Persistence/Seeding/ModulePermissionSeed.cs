// <copyright file="ModulePermissionSeed.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// The access rules of one module.
/// </summary>
public sealed record ModulePermissionSeed
{
    /// <summary>
    /// Gets the module key.
    /// </summary>
    public string Module { get; init; } = string.Empty;

    /// <summary>
    /// Gets the roles allowed to read.
    /// </summary>
    public IReadOnlyList<string> Read { get; init; } = [];

    /// <summary>
    /// Gets the roles allowed to write.
    /// </summary>
    public IReadOnlyList<string> Write { get; init; } = [];

    /// <summary>
    /// Gets the extra permission names that open the read access.
    /// </summary>
    public IReadOnlyList<string> ReadGrants { get; init; } = [];

    /// <summary>
    /// Gets the extra permission names that open the write access.
    /// </summary>
    public IReadOnlyList<string> WriteGrants { get; init; } = [];
}
