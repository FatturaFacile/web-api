// <copyright file="BondedMrnLotProposal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.BondedWarehouses;

/// <summary>
/// An MRN lot proposed by an accepted customs import declaration ("customs_bonded_mrn_lot_proposals"): pending until it is
/// registered in a warehouse authorization or rejected.
/// </summary>
public sealed class BondedMrnLotProposal : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the customs declaration.</summary>
    public Guid CustomsDeclarationId { get; set; }

    /// <summary>Gets or sets the declaration item.</summary>
    public Guid CustomsDeclarationItemId { get; set; }

    /// <summary>Gets or sets what triggered the proposal.</summary>
    public string Trigger { get; set; } = string.Empty;

    /// <summary>Gets or sets the MRN.</summary>
    public string Mrn { get; set; } = string.Empty;

    /// <summary>Gets or sets the item number.</summary>
    public int MrnItemNumber { get; set; }

    /// <summary>Gets or sets the product.</summary>
    public Guid? ProductId { get; set; }

    /// <summary>Gets or sets the TARIC code.</summary>
    public string TaricHsCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the country of origin.</summary>
    public string? CountryOfOrigin { get; set; }

    /// <summary>Gets or sets a value indicating whether the origin is preferential.</summary>
    public bool PreferentialOrigin { get; set; }

    /// <summary>Gets or sets the suggested quantity.</summary>
    public decimal? SuggestedQuantity { get; set; }

    /// <summary>Gets or sets the net weight.</summary>
    public decimal NetWeightKg { get; set; }

    /// <summary>Gets or sets the gross weight.</summary>
    public decimal GrossWeightKg { get; set; }

    /// <summary>Gets or sets the customs statistical value.</summary>
    public decimal CustomsStatisticalValue { get; set; }

    /// <summary>Gets or sets the duty rate.</summary>
    public decimal? DutyRatePercent { get; set; }

    /// <summary>Gets or sets the entry date.</summary>
    public DateOnly EntryDate { get; set; }

    /// <summary>Gets or sets the only usable authorization, when there is one.</summary>
    public Guid? SuggestedAuthorizationId { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = BondedWarehouseVocabulary.ProposalPending;

    /// <summary>Gets or sets the registered lot.</summary>
    public Guid? BondedMrnLotId { get; set; }

    /// <summary>Gets or sets why the proposal was rejected or not registered automatically.</summary>
    public string? FailureReason { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
