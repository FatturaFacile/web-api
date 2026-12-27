// <copyright file="PlatformScaleAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Enums;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Checks the module of a dataset for the current user.</summary>
/// <param name="gate">The module gate.</param>
/// <param name="currentUser">The user.</param>
/// <param name="tenants">The tenant.</param>
public sealed class PlatformScaleAccess(IModuleAccessGate gate, ICurrentUserService currentUser, ITenantProvider tenants)
{
    /// <summary>Whether the user may access a module.</summary>
    /// <param name="module">The module.</param>
    /// <param name="level">The level.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>True when allowed.</returns>
    public Task<bool> AllowsAsync(string module, ModuleAccessLevel level, CancellationToken cancellationToken) =>
        gate.AllowsAsync(currentUser.UserId, tenants.TenantId, module, level, cancellationToken);

    /// <summary>Refuses a user without access.</summary>
    /// <param name="module">The module.</param>
    /// <param name="level">The level.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The access is refused.</exception>
    public async Task RequireAsync(string module, ModuleAccessLevel level, CancellationToken cancellationToken)
    {
        if (!await AllowsAsync(module, level, cancellationToken).ConfigureAwait(false))
        {
            throw PlatformScaleErrors.ModuleDenied();
        }
    }
}
