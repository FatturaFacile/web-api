// <copyright file="PflProject.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>A project of the project portfolio.</summary>
public sealed class PflProject : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the code, unique in the company.</summary>
    public string ProjectCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the legal entity.</summary>
    public Guid? LegalEntityId { get; set; }

    /// <summary>Gets or sets the customer.</summary>
    public Guid? CustomerId { get; set; }

    /// <summary>Gets or sets the project manager.</summary>
    public Guid? ProjectManagerUserId { get; set; }

    /// <summary>Gets or sets the type.</summary>
    public string ProjectType { get; set; } = PflVocabulary.ClientBillable;

    /// <summary>Gets or sets the billing model.</summary>
    public string BillingModel { get; set; } = PflVocabulary.TimeAndMaterials;

    /// <summary>Gets or sets the cost center.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the planned start.</summary>
    public DateOnly? StartDate { get; set; }

    /// <summary>Gets or sets the planned end.</summary>
    public DateOnly? TargetEndDate { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = PflVocabulary.Planning;

    /// <summary>Gets or sets the CUP code of a public contract.</summary>
    public string? CupCode { get; set; }

    /// <summary>Gets or sets the CIG code of a public contract.</summary>
    public string? CigCode { get; set; }

    /// <summary>Gets or sets the contract number.</summary>
    public string? ContractNumber { get; set; }

    /// <summary>Gets or sets the convention code.</summary>
    public string? ConventionCode { get; set; }

    /// <summary>Gets or sets the FatturaPA reference block.</summary>
    public string? PaDocumentType { get; set; }

    /// <summary>Gets or sets a value indicating whether the project is a template.</summary>
    public bool IsTemplate { get; set; }

    /// <summary>Gets or sets the name of the template.</summary>
    public string? TemplateName { get; set; }

    /// <summary>Gets or sets the planned hours.</summary>
    public decimal PlannedHours { get; set; }

    /// <summary>Gets or sets the actual hours.</summary>
    public decimal ActualHours { get; set; }

    /// <summary>Gets or sets the planned cost.</summary>
    public decimal PlannedCost { get; set; }

    /// <summary>Gets or sets the actual cost.</summary>
    public decimal ActualCost { get; set; }

    /// <summary>Gets or sets the planned revenue.</summary>
    public decimal PlannedRevenue { get; set; }

    /// <summary>Gets or sets the progress, 0 to 100.</summary>
    public decimal PercentComplete { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
