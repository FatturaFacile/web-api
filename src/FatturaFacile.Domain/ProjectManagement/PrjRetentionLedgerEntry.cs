// <copyright file="PrjRetentionLedgerEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>A movement of the guarantee retention of a billing contract: an amount withheld by an invoice or released to the customer's payment.</summary>
public sealed class PrjRetentionLedgerEntry : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the company.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the billing contract.</summary>
    public Guid BillingContractId { get; set; }

    /// <summary>Gets or sets the certificate that withheld the amount.</summary>
    public Guid? SalCertificateId { get; set; }

    /// <summary>Gets or sets the type: withheld or released.</summary>
    public string EntryType { get; set; } = PrjBillingVocabulary.RetentionWithheld;

    /// <summary>Gets or sets the amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the date of the movement.</summary>
    public DateOnly EntryDate { get; set; }

    /// <summary>Gets or sets the reason.</summary>
    public string? Reason { get; set; }

    /// <summary>Gets or sets the billing event of the movement.</summary>
    public Guid? BillingEventId { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Assigns the company.</summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
