// <copyright file="RoleRuleAttribute.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Roles;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FatturaFacile.Api.Authorization;

/// <summary>
/// Names the catalogue permission an action stands for, so that the attribute-based rules of custom roles are applied to
/// it after [ModuleAccess]. It can only refuse.
/// </summary>
/// <param name="permission">The permission key.</param>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
public sealed class RoleRuleAttribute(string permission) : Attribute, IAsyncActionFilter
{
    /// <summary>Gets the permission key.</summary>
    public string Permission { get; } = permission;

    /// <inheritdoc/>
    public Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(next);
        return ExecuteAsync(context, next);
    }

    private async Task ExecuteAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var guard = context.HttpContext.RequestServices.GetRequiredService<RoleRestrictionGuard>();
        await guard.EnsureAllowedAsync(Permission, context.HttpContext.RequestAborted).ConfigureAwait(false);
        _ = await next().ConfigureAwait(false);
    }
}
