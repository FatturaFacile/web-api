// <copyright file="TenantPlanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// The plan of a company: the effective limits and how much of them is used.
/// </summary>
public sealed class TenantPlanDto
{
    /// <summary>
    /// Gets the plan code.
    /// </summary>
    public string PlanCode { get; init; } = string.Empty;

    /// <summary>
    /// Gets the plans of the platform with their default limits.
    /// </summary>
    public IReadOnlyList<AccessPlanDefinition> Plans { get; init; } = [];

    /// <summary>
    /// Gets the effective maximum number of active people, <see langword="null"/> for unlimited.
    /// </summary>
    public int? MaxUsers { get; init; }

    /// <summary>
    /// Gets the number of active (not suspended) people.
    /// </summary>
    public int ActiveUsers { get; init; }

    /// <summary>
    /// Gets the number of open invitations that did not expire.
    /// </summary>
    public int PendingInvitations { get; init; }

    /// <summary>
    /// Gets the effective maximum number of custom roles, <see langword="null"/> for unlimited.
    /// </summary>
    public int? MaxCustomRoles { get; init; }

    /// <summary>
    /// Gets the number of custom roles in use.
    /// </summary>
    public int CustomRoles { get; init; }
}
