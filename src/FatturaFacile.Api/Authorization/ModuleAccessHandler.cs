// <copyright file="ModuleAccessHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Platform.Access;
using Microsoft.AspNetCore.Authorization;

namespace FatturaFacile.Api.Authorization;

/// <summary>
/// Evaluates <see cref="ModuleAccessRequirement"/> with the <see cref="IModuleAccessGate"/> (deny rules, owner
/// exemption, role lists, wildcard, grants) for the user and the tenant resolved for the request.
/// </summary>
/// <param name="gate">The module access gate.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenantProvider">The tenant provider.</param>
public sealed class ModuleAccessHandler(IModuleAccessGate gate, ICurrentUserService currentUser, ITenantProvider tenantProvider)
    : AuthorizationHandler<ModuleAccessRequirement>
{
    /// <inheritdoc/>
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, ModuleAccessRequirement requirement)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(requirement);
        return HandleCoreAsync(context, requirement);
    }

    private async Task HandleCoreAsync(AuthorizationHandlerContext context, ModuleAccessRequirement requirement)
    {
        if (await gate.AllowsAsync(currentUser.UserId, tenantProvider.TenantId, requirement.Module, requirement.Access).ConfigureAwait(false))
        {
            context.Succeed(requirement);
            return;
        }

        context.Fail(new ModuleAccessFailureReason(this, requirement));
    }
}
