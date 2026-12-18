// <copyright file="PrjWipValuation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>An earned value and work in progress valuation of a project at a date, under the Italian (OIC 23) or Swiss (FER 22) standard.</summary>
public sealed class PrjWipValuation : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the valuation date.</summary>
    public DateOnly AsOfDate { get; set; }

    /// <summary>Gets or sets the planned value.</summary>
    public decimal PvBcws { get; set; }

    /// <summary>Gets or sets the earned value.</summary>
    public decimal EvBcwp { get; set; }

    /// <summary>Gets or sets the actual cost.</summary>
    public decimal AcAcwp { get; set; }

    /// <summary>Gets or sets the cost variance.</summary>
    public decimal Cv { get; set; }

    /// <summary>Gets or sets the schedule variance.</summary>
    public decimal Sv { get; set; }

    /// <summary>Gets or sets the cost performance index.</summary>
    public decimal Cpi { get; set; } = 1m;

    /// <summary>Gets or sets the schedule performance index.</summary>
    public decimal Spi { get; set; } = 1m;

    /// <summary>Gets or sets the estimate to complete.</summary>
    public decimal Etc { get; set; }

    /// <summary>Gets or sets the estimate at completion.</summary>
    public decimal Eac { get; set; }

    /// <summary>Gets or sets the percentage of completion.</summary>
    public decimal PocPct { get; set; }

    /// <summary>Gets or sets the work in progress asset.</summary>
    public decimal AccruedWipAssetAmount { get; set; }

    /// <summary>Gets or sets the deferred revenue liability.</summary>
    public decimal DeferredRevenueLiabilityAmount { get; set; }

    /// <summary>Gets or sets the onerous contract loss provision.</summary>
    public decimal OnerousContractLossProvisionAmount { get; set; }

    /// <summary>Gets or sets the accounting standard applied.</summary>
    public string StandardApplied { get; set; } = string.Empty;

    /// <summary>Gets or sets the journal entry, once posted.</summary>
    public Guid? JournalEntryId { get; set; }

    /// <summary>Gets or sets the tax schedule and the journal lines, as JSON.</summary>
    public string? TaxSchedulePayload { get; set; }

    /// <summary>Gets or sets a value indicating whether the estimate at completion exceeds the contracted revenue.</summary>
    public bool CfoRedAlertTriggered { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
