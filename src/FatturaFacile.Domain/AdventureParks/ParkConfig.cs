// <copyright file="ParkConfig.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// Operating parameters of a park (one row per company); the defaults come from <see cref="AdventureParksDefaults"/>.
/// </summary>
public sealed class ParkConfig : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the minutes the harnesses are held before and after a slot.</summary>
    public int BufferMinutes { get; set; } = AdventureParksDefaults.BufferMinutes;

    /// <summary>Gets or sets the students per free teacher.</summary>
    public int TeacherFreeRatio { get; set; } = AdventureParksDefaults.TeacherFreeRatio;

    /// <summary>Gets or sets the free teachers per disabled student.</summary>
    public int TeacherFreePerDisabled { get; set; } = AdventureParksDefaults.TeacherFreePerDisabled;

    /// <summary>Gets or sets the seats of the picnic area.</summary>
    public int PicnicCapacity { get; set; } = AdventureParksDefaults.PicnicCapacity;

    /// <summary>Gets or sets the version of the legal text of the waiver.</summary>
    public string WaiverVersionId { get; set; } = AdventureParksDefaults.WaiverVersionId;

    /// <summary>Gets or sets the wristband colours, or <see langword="null"/> for the defaults.</summary>
    public IReadOnlyList<string>? WristbandPalette { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
