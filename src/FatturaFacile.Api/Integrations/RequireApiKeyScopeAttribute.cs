// <copyright file="RequireApiKeyScopeAttribute.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Integrations;

/// <summary>
/// Authenticates a public API action with an API key holding a scope (Laravel "api.key" and "api.scope"). The key alone
/// fixes the tenant.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class RequireApiKeyScopeAttribute : TypeFilterAttribute
{
    /// <summary>Initializes a new instance of the <see cref="RequireApiKeyScopeAttribute"/> class.</summary>
    /// <param name="scope">The required scope.</param>
    public RequireApiKeyScopeAttribute(string scope)
        : base(typeof(ApiKeyAuthorizationFilter))
    {
        Scope = scope;
        Arguments = [scope];
    }

    /// <summary>Gets the required scope.</summary>
    public string Scope { get; }
}
