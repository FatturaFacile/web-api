// <copyright file="NonCompliantComponentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.Compliance;

/// <summary>A component that is not compliant.</summary>
public sealed record NonCompliantComponentDto
{
    /// <summary>Gets the item.</summary>
    public Guid MfgItemId { get; init; }

    /// <summary>Gets the code.</summary>
    public string ItemCode { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string ItemName { get; init; } = string.Empty;

    /// <summary>Gets the revision looked at.</summary>
    public string Revision { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether RoHS and REACH are met.</summary>
    public bool RohsAndReachCompliant { get; init; }

    /// <summary>Gets a value indicating whether the conflict minerals rules are met.</summary>
    public bool ConflictMineralsCompliant { get; init; }
}
