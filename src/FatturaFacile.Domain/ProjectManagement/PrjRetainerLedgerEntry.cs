// <copyright file="PrjRetainerLedgerEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>A movement of the prepaid retainer (hour bank) of a billing contract: a top-up or the consumption of approved hours.</summary>
public sealed class PrjRetainerLedgerEntry : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the company.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the billing contract.</summary>
    public Guid BillingContractId { get; set; }

    /// <summary>Gets or sets the type: top_up or consumption.</summary>
    public string EntryType { get; set; } = PrjBillingVocabulary.RetainerTopUp;

    /// <summary>Gets or sets the kind of document the consumption burned, if any.</summary>
    public string? SourceType { get; set; }

    /// <summary>Gets or sets the document the consumption burned (the time entry).</summary>
    public Guid? SourceId { get; set; }

    /// <summary>Gets or sets the date of the movement.</summary>
    public DateOnly EntryDate { get; set; }

    /// <summary>Gets or sets the hours.</summary>
    public decimal Hours { get; set; }

    /// <summary>Gets or sets the amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the hours left after the movement.</summary>
    public decimal BalanceHoursAfter { get; set; }

    /// <summary>Gets or sets the amount left after the movement.</summary>
    public decimal BalanceAmountAfter { get; set; }

    /// <summary>Gets or sets the note.</summary>
    public string? Note { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Assigns the company.</summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
