// <copyright file="AdminAccessCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// The fixed vocabulary of the platform administration: assignable roles, module access levels and plans.
/// </summary>
public static class AdminAccessCatalog
{
    /// <summary>
    /// The module access level that follows the role.
    /// </summary>
    public const string LevelDefault = "default";

    /// <summary>
    /// The module access level that denies the module.
    /// </summary>
    public const string LevelBlocked = "blocked";

    /// <summary>
    /// The module access level that allows reading only.
    /// </summary>
    public const string LevelRead = "read";

    /// <summary>
    /// The module access level that allows reading and writing.
    /// </summary>
    public const string LevelWrite = "write";

    /// <summary>
    /// Gets the roles a platform administrator can assign.
    /// </summary>
    public static IReadOnlyList<string> Roles { get; } =
    [
        "owner",
        "admin",
        "accountant",
        "accountant_readonly",
        "secretary",
        "customs",
        "childcare_manager",
        "educator",
        "receptionist",
        "technician",
        "member",
    ];

    /// <summary>
    /// Gets the module access levels.
    /// </summary>
    public static IReadOnlyList<string> Levels { get; } = [LevelDefault, LevelBlocked, LevelRead, LevelWrite];

    /// <summary>
    /// Gets the plans with their default limits.
    /// </summary>
    public static IReadOnlyList<AccessPlanDefinition> Plans { get; } =
    [
        new("starter", MaxUsers: 3, MaxCustomRoles: 0),
        new("standard", MaxUsers: 10, MaxCustomRoles: 3),
        new("professional", MaxUsers: 50, MaxCustomRoles: 20),
        new("enterprise", MaxUsers: null, MaxCustomRoles: null),
    ];

    /// <summary>
    /// Gets the plan codes.
    /// </summary>
    public static IReadOnlyList<string> PlanCodes { get; } = [.. Plans.Select(p => p.Code)];

    /// <summary>
    /// Finds a plan.
    /// </summary>
    /// <param name="code">The plan code.</param>
    /// <returns>The plan, or <see langword="null"/> when the code is unknown.</returns>
    public static AccessPlanDefinition? FindPlan(string? code) =>
        Plans.FirstOrDefault(p => string.Equals(p.Code, code, StringComparison.Ordinal));
}
