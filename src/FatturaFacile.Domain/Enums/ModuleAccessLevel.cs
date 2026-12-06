// <copyright file="ModuleAccessLevel.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Enums;

/// <summary>
/// Access level checked by the module access gate: safe HTTP methods need <see cref="Read"/>, every other method
/// needs <see cref="Write"/> unless the route overrides it.
/// </summary>
public enum ModuleAccessLevel
{
    /// <summary>
    /// Read access (GET, HEAD, OPTIONS).
    /// </summary>
    Read = 0,

    /// <summary>
    /// Write access (POST, PUT, PATCH, DELETE).
    /// </summary>
    Write = 1,
}
