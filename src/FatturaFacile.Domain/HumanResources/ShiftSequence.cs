// <copyright file="ShiftSequence.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>An ordered list of shift type identifiers that a pattern turns into days; a null step is a free day.</summary>
public sealed class ShiftSequence : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name, unique within the company.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the pattern (see <see cref="ShiftSequencePatterns"/>).</summary>
    public string Pattern { get; set; } = ShiftSequencePatterns.Rotation;

    /// <summary>Gets or sets the steps, as a JSON array of shift type identifiers and nulls.</summary>
    public string Steps { get; set; } = "[]";

    /// <summary>Gets or sets a value indicating whether public holidays stay free.</summary>
    public bool SkipHolidays { get; set; }

    /// <summary>Gets or sets a value indicating whether the sequence is generated.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
