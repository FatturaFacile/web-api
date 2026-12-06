// <copyright file="ModuleAccessFailureReason.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Authorization;

namespace FatturaFacile.Api.Authorization;

/// <summary>
/// Failure reason of a denied module access, carrying the requirement for the problem response.
/// </summary>
public sealed class ModuleAccessFailureReason : AuthorizationFailureReason
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ModuleAccessFailureReason"/> class.
    /// </summary>
    /// <param name="handler">The handler.</param>
    /// <param name="requirement">The denied requirement.</param>
    public ModuleAccessFailureReason(IAuthorizationHandler handler, ModuleAccessRequirement requirement)
        : base(handler, "Module access denied.")
    {
        ArgumentNullException.ThrowIfNull(requirement);
        Requirement = requirement;
    }

    /// <summary>
    /// Gets the denied requirement.
    /// </summary>
    public ModuleAccessRequirement Requirement { get; }
}
