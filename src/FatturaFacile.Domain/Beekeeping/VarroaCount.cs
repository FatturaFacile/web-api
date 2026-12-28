// <copyright file="VarroaCount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Beekeeping;

/// <summary>
/// A mite drop count of a hive, in mites per day ("bee_varroa_counts").
/// </summary>
public sealed class VarroaCount : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the hive.</summary>
    public Guid HiveId { get; set; }

    /// <summary>Gets or sets the treatment the count follows.</summary>
    public Guid? TreatmentId { get; set; }

    /// <summary>Gets or sets the counting day.</summary>
    public DateOnly CountedOn { get; set; }

    /// <summary>Gets or sets the count type.</summary>
    public string CountType { get; set; } = string.Empty;

    /// <summary>Gets or sets the mites dropped per day.</summary>
    public decimal MitesPerDay { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
