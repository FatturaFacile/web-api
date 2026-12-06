// <copyright file="ModuleAccessAttribute.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace FatturaFacile.Api.Authorization;

/// <summary>
/// Requires an authenticated user whose tenant roles grant the given access to a module. The requirement is built
/// per attribute (<see cref="IAuthorizationRequirementData"/>), so no named policy has to be registered per module.
/// </summary>
/// <param name="module">The module key.</param>
/// <param name="access">The access level.</param>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class ModuleAccessAttribute(string module, ModuleAccessLevel access = ModuleAccessLevel.Read) : AuthorizeAttribute, IAuthorizationRequirementData
{
    /// <summary>
    /// Gets the module key.
    /// </summary>
    public string Module { get; } = module;

    /// <summary>
    /// Gets the access level.
    /// </summary>
    public ModuleAccessLevel Access { get; } = access;

    /// <inheritdoc/>
    public IEnumerable<IAuthorizationRequirement> GetRequirements()
    {
        yield return new ModuleAccessRequirement(Module, Access);
    }
}
