// <copyright file="BondedMrnLot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.BondedWarehouses;

/// <summary>
/// The bonded stock of one MRN and declaration item ("customs_bonded_mrn_lots"). The remaining figures are the balances
/// still under customs supervision.
/// </summary>
public sealed class BondedMrnLot : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the authorization.</summary>
    public Guid AuthorizationId { get; set; }

    /// <summary>Gets or sets the MRN.</summary>
    public string MrnNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the declaration item.</summary>
    public int MrnItemNumber { get; set; } = 1;

    /// <summary>Gets or sets the inbound declaration type.</summary>
    public string DeclarationType { get; set; } = BondedWarehouseVocabulary.Im7;

    /// <summary>Gets or sets the entry date.</summary>
    public DateOnly EntryDate { get; set; }

    /// <summary>Gets or sets the product.</summary>
    public Guid ProductId { get; set; }

    /// <summary>Gets or sets the warehouse management lot.</summary>
    public Guid? WmsLotId { get; set; }

    /// <summary>Gets or sets the TARIC code.</summary>
    public string TaricHsCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the country of origin.</summary>
    public string CountryOfOrigin { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the origin is preferential.</summary>
    public bool PreferentialOrigin { get; set; }

    /// <summary>Gets or sets the preferential agreement.</summary>
    public string? PreferentialAgreementCode { get; set; }

    /// <summary>Gets or sets the quantity entered.</summary>
    public decimal InitialQuantity { get; set; }

    /// <summary>Gets or sets the quantity left.</summary>
    public decimal RemainingQuantity { get; set; }

    /// <summary>Gets or sets the unit of measure.</summary>
    public string UnitOfMeasure { get; set; } = "EA";

    /// <summary>Gets or sets the net weight entered.</summary>
    public decimal InitialNetWeightKg { get; set; }

    /// <summary>Gets or sets the net weight left.</summary>
    public decimal RemainingNetWeightKg { get; set; }

    /// <summary>Gets or sets the gross weight entered.</summary>
    public decimal InitialGrossWeightKg { get; set; }

    /// <summary>Gets or sets the gross weight left.</summary>
    public decimal RemainingGrossWeightKg { get; set; }

    /// <summary>Gets or sets the customs statistical value.</summary>
    public decimal CustomsStatisticalValue { get; set; }

    /// <summary>Gets or sets the duty rate.</summary>
    public decimal DutyRatePercent { get; set; }

    /// <summary>Gets or sets the VAT rate.</summary>
    public decimal VatRatePercent { get; set; }

    /// <summary>Gets or sets the duty suspended on entry.</summary>
    public decimal SuspendedDutyAmount { get; set; }

    /// <summary>Gets or sets the VAT suspended on entry.</summary>
    public decimal SuspendedVatAmount { get; set; }

    /// <summary>Gets or sets the guarantee still engaged by the lot.</summary>
    public decimal CguEngagedAmount { get; set; }

    /// <summary>Gets or sets the customs status.</summary>
    public string CustomsStatus { get; set; } = BondedWarehouseVocabulary.StatusSuspended;

    /// <summary>Gets or sets the optimistic concurrency counter of the balances.</summary>
    public int Revision { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
