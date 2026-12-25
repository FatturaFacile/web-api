// <copyright file="IntercompanyScopeCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// One check of the scope of a consolidation.
/// </summary>
public sealed record IntercompanyScopeCheckDto
{
    /// <summary>Gets the code of the check.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether it passed.</summary>
    public bool Passed { get; init; }

    /// <summary>Gets the entity the check is about, if any.</summary>
    public Guid? EntityTenantId { get; init; }

    /// <summary>Gets what was found.</summary>
    public string? Detail { get; init; }
}
