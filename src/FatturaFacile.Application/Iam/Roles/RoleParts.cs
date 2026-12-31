// <copyright file="RoleParts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>The parts of a role a response carries.</summary>
[Flags]
public enum RoleParts
{
    /// <summary>The role alone.</summary>
    None = 0,

    /// <summary>The permissions.</summary>
    Permissions = 1,

    /// <summary>The attribute-based rules.</summary>
    AbacRules = 2,

    /// <summary>The field policies.</summary>
    FieldPolicies = 4,

    /// <summary>Everything.</summary>
    All = Permissions | AbacRules | FieldPolicies,
}
