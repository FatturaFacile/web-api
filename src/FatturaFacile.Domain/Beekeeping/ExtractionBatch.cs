// <copyright file="ExtractionBatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Beekeeping;

/// <summary>
/// An extraction batch: the HACCP lot every jar traces back to ("bee_extraction_batches").
/// </summary>
public sealed class ExtractionBatch : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the lot code, unique in the tenant.</summary>
    public string LotCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the extraction date.</summary>
    public DateOnly ExtractedOn { get; set; }

    /// <summary>Gets or sets the botanical origin.</summary>
    public string BotanicalOrigin { get; set; } = string.Empty;

    /// <summary>Gets or sets the extracted honey in kilograms.</summary>
    public decimal ExtractedKg { get; set; }

    /// <summary>Gets or sets the number of harvested hives.</summary>
    public int HivesHarvested { get; set; }

    /// <summary>Gets or sets the maturation tank.</summary>
    public string? TankCode { get; set; }

    /// <summary>Gets or sets the decanting date.</summary>
    public DateOnly? DecantedOn { get; set; }

    /// <summary>Gets or sets the moisture in percent.</summary>
    public decimal? MoisturePct { get; set; }

    /// <summary>Gets or sets the HMF in mg/kg.</summary>
    public decimal? HmfMgKg { get; set; }

    /// <summary>Gets or sets the organoleptic notes.</summary>
    public string? OrganolepticNotes { get; set; }

    /// <summary>Gets or sets the process notes.</summary>
    public string? ProcessNotes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
