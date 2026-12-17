// <copyright file="QualityCheckParameter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Quality;

/// <summary>One verified characteristic of a control plan.</summary>
public sealed class QualityCheckParameter : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the control plan.</summary>
    public Guid ControlPlanId { get; set; }

    /// <summary>Gets or sets the position in the plan.</summary>
    public int Sequence { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the check type.</summary>
    public string CheckType { get; set; } = string.Empty;

    /// <summary>Gets or sets the nominal value.</summary>
    public decimal? NominalValue { get; set; }

    /// <summary>Gets or sets the lower specification limit.</summary>
    public decimal? LowerLimit { get; set; }

    /// <summary>Gets or sets the upper specification limit.</summary>
    public decimal? UpperLimit { get; set; }

    /// <summary>Gets or sets the unit.</summary>
    public string? Unit { get; set; }

    /// <summary>Gets or sets a value indicating whether one failure rejects the lot.</summary>
    public bool IsCritical { get; set; }

    /// <summary>Gets or sets the kind of instrument needed.</summary>
    public string? InstrumentType { get; set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
