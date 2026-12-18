// <copyright file="PrjBillingEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>One billing of a project: a time and materials, milestone or SAL invoice, or a retention release.</summary>
public sealed class PrjBillingEvent : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the company.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the type (see the event constants of <see cref="PrjBillingVocabulary"/>).</summary>
    public string EventType { get; set; } = string.Empty;

    /// <summary>Gets or sets the milestone, certificate or contract the event comes from.</summary>
    public Guid? SourceReferenceId { get; set; }

    /// <summary>Gets or sets the amount billed.</summary>
    public decimal BillingAmount { get; set; }

    /// <summary>Gets or sets the status: invoiced or settled.</summary>
    public string Status { get; set; } = PrjBillingVocabulary.EventInvoiced;

    /// <summary>Gets or sets the sales invoice.</summary>
    public Guid? InvoiceId { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Assigns the company.</summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
