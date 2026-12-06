// <copyright file="ModulePermissionSeedFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// The module access rules exported from Laravel "config/permissions.php".
/// </summary>
public sealed record ModulePermissionSeedFile
{
    /// <summary>
    /// Gets the roles limited to safe HTTP methods.
    /// </summary>
    public IReadOnlyList<string> ReadOnlyRoles { get; init; } = [];

    /// <summary>
    /// Gets the Laravel route names a read-only role may call with unsafe methods.
    /// </summary>
    public IReadOnlyList<string> ReadOnlySafeRoutes { get; init; } = [];

    /// <summary>
    /// Gets the modules.
    /// </summary>
    public IReadOnlyList<ModulePermissionSeed> Modules { get; init; } = [];
}
