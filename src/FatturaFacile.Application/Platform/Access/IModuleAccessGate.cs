// <copyright file="IModuleAccessGate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;

namespace FatturaFacile.Application.Platform.Access;

/// <summary>
/// The hybrid RBAC gate of the modules (Laravel "ModuleAccessGate"): the role of the user in the tenant, or a granular
/// grant on the membership, opens a module; an explicit "deny:" permission closes it to everyone but the owner.
/// </summary>
public interface IModuleAccessGate
{
    /// <summary>
    /// Determines whether a user may access a module of a tenant.
    /// </summary>
    /// <param name="userId">The user, or <see langword="null"/> when anonymous.</param>
    /// <param name="tenantId">The tenant, or <see langword="null"/> when none is active.</param>
    /// <param name="module">The module key.</param>
    /// <param name="access">The access level.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the access is allowed.</returns>
    /// <exception cref="InvalidOperationException">The module is not in the access configuration.</exception>
    public Task<bool> AllowsAsync(Guid? userId, Guid? tenantId, string module, ModuleAccessLevel access, CancellationToken cancellationToken = default);
}
