// <copyright file="Hive.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Beekeeping;

/// <summary>
/// A hive or nucleus with its queen and the colony figures of the last inspection ("bee_hives").
/// </summary>
public sealed class Hive : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the apiary the hive stands in.</summary>
    public Guid ApiaryId { get; set; }

    /// <summary>Gets or sets the hive code, unique among the live hives of the tenant.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the public token printed on the QR label.</summary>
    public string QrToken { get; set; } = string.Empty;

    /// <summary>Gets or sets the hive type.</summary>
    public string HiveType { get; set; } = string.Empty;

    /// <summary>Gets or sets the colony origin.</summary>
    public string Origin { get; set; } = "split";

    /// <summary>Gets or sets the colony status.</summary>
    public string Status { get; set; } = "active";

    /// <summary>Gets or sets a value indicating whether the hive is a nucleus.</summary>
    public bool IsNucleus { get; set; }

    /// <summary>Gets or sets the year the queen was born.</summary>
    public int? QueenYear { get; set; }

    /// <summary>Gets or sets the international marking colour of the queen, derived from her year.</summary>
    public string? QueenMarkingColor { get; set; }

    /// <summary>Gets or sets a value indicating whether the queen is clipped.</summary>
    public bool QueenClipped { get; set; }

    /// <summary>Gets or sets the genetic line of the queen.</summary>
    public string? QueenGeneticLine { get; set; }

    /// <summary>Gets or sets the breeder of the queen.</summary>
    public string? QueenBreeder { get; set; }

    /// <summary>Gets or sets the pedigree reference of the queen.</summary>
    public string? QueenPedigreeRef { get; set; }

    /// <summary>Gets or sets the queen status.</summary>
    public string QueenStatus { get; set; } = "present_laying";

    /// <summary>Gets or sets the number of brood frames.</summary>
    public int BroodFrames { get; set; }

    /// <summary>Gets or sets the number of store frames.</summary>
    public int StoreFrames { get; set; }

    /// <summary>Gets or sets the number of honey supers on the hive.</summary>
    public int SupersCount { get; set; }

    /// <summary>Gets or sets the colony strength score (1 to 5).</summary>
    public int StrengthScore { get; set; } = 3;

    /// <summary>Gets or sets the temperament note.</summary>
    public string? Temperament { get; set; }

    /// <summary>Gets or sets the installation date.</summary>
    public DateOnly? InstalledOn { get; set; }

    /// <summary>Gets or sets free notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
