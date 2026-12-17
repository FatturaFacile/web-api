// <copyright file="PflProjectDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>A portfolio project.</summary>
public sealed record PflProjectDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the code, unique in the company.</summary>
    public string ProjectCode { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the legal entity.</summary>
    public Guid? LegalEntityId { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid? CustomerId { get; init; }

    /// <summary>Gets the type.</summary>
    public string ProjectType { get; init; } = string.Empty;

    /// <summary>Gets the billing model.</summary>
    public string BillingModel { get; init; } = string.Empty;

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the planned start.</summary>
    public DateOnly? StartDate { get; init; }

    /// <summary>Gets the planned end.</summary>
    public DateOnly? TargetEndDate { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the CUP code of a public contract.</summary>
    public string? CupCode { get; init; }

    /// <summary>Gets the CIG code of a public contract.</summary>
    public string? CigCode { get; init; }

    /// <summary>Gets the contract number.</summary>
    public string? ContractNumber { get; init; }

    /// <summary>Gets the convention code.</summary>
    public string? ConventionCode { get; init; }

    /// <summary>Gets the FatturaPA reference block.</summary>
    public string? PaDocumentType { get; init; }

    /// <summary>Gets or initializes a value indicating whether the project is a template.</summary>
    public bool IsTemplate { get; init; }

    /// <summary>Gets the name of the template.</summary>
    public string? TemplateName { get; init; }

    /// <summary>Gets the planned hours.</summary>
    public decimal PlannedHours { get; init; }

    /// <summary>Gets the actual hours.</summary>
    public decimal ActualHours { get; init; }

    /// <summary>Gets the planned cost.</summary>
    public decimal PlannedCost { get; init; }

    /// <summary>Gets the actual cost.</summary>
    public decimal ActualCost { get; init; }

    /// <summary>Gets the planned revenue.</summary>
    public decimal PlannedRevenue { get; init; }

    /// <summary>Gets the progress, 0 to 100.</summary>
    public decimal PercentComplete { get; init; }

    /// <summary>Gets the project manager.</summary>
    public Guid? ProjectManagerId { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the last change.</summary>
    public DateTime? UpdatedAt { get; init; }
}
