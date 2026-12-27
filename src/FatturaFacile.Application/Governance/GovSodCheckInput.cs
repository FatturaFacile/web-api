// <copyright file="GovSodCheckInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>A role with permissions to test before assigning them.</summary>
public sealed class GovSodCheckInput
{
    /// <summary>Gets or sets the role.</summary>
    public string? Role { get; set; }

    /// <summary>Gets or sets the permissions.</summary>
    public IReadOnlyList<string>? Permissions { get; set; }
}
