// <copyright file="ProjectDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>A project.</summary>
public sealed record ProjectDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string ProjectNumber { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the project type.</summary>
    public string ProjectType { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the billing method.</summary>
    public string BillingMethod { get; init; } = string.Empty;

    /// <summary>Gets the revenue recognition method.</summary>
    public string? RevenueRecognitionMethod { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid ContactId { get; init; }

    /// <summary>Gets the parent project.</summary>
    public Guid? ParentProjectId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the project manager.</summary>
    public Guid ProjectManagerUserId { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the contract value.</summary>
    public decimal ContractValue { get; init; }

    /// <summary>Gets the progress.</summary>
    public decimal ProgressPercentage { get; init; }

    /// <summary>Gets the health.</summary>
    public string HealthStatus { get; init; } = string.Empty;

    /// <summary>Gets the CUP code.</summary>
    public string? CupCode { get; init; }

    /// <summary>Gets the CIG code.</summary>
    public string? CigCode { get; init; }

    /// <summary>Gets the FatturaPA block of the codes.</summary>
    public string SdiReferenceBlock { get; init; } = string.Empty;

    /// <summary>Gets the industry.</summary>
    public string SectorType { get; init; } = string.Empty;

    /// <summary>Gets the working-day flags.</summary>
    public string WorkingDaysMask { get; init; } = string.Empty;

    /// <summary>Gets the non working dates.</summary>
    public IReadOnlyList<string> NonWorkingDates { get; init; } = [];

    /// <summary>Gets a value indicating whether the plan is scheduled automatically.</summary>
    public bool AutoSchedule { get; init; }

    /// <summary>Gets the target margin.</summary>
    public decimal? TargetMarginPercent { get; init; }

    /// <summary>Gets the planned start.</summary>
    public DateOnly PlannedStartDate { get; init; }

    /// <summary>Gets the planned end.</summary>
    public DateOnly PlannedEndDate { get; init; }

    /// <summary>Gets the actual start.</summary>
    public DateOnly? ActualStartDate { get; init; }

    /// <summary>Gets the actual end.</summary>
    public DateOnly? ActualEndDate { get; init; }

    /// <summary>Gets the baseline start.</summary>
    public DateOnly? BaselineStartDate { get; init; }

    /// <summary>Gets the baseline end.</summary>
    public DateOnly? BaselineEndDate { get; init; }

    /// <summary>Gets when the schedule baseline was frozen.</summary>
    public DateTime? BaselinedAt { get; init; }

    /// <summary>Gets when the project was closed.</summary>
    public DateTime? ClosedAt { get; init; }

    /// <summary>Gets when the project was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when the project was changed.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets the phases; only on a single project.</summary>
    public IReadOnlyList<ProjectPhaseDto>? Phases { get; init; }

    /// <summary>Gets the milestones; only on a single project.</summary>
    public IReadOnlyList<ProjectMilestoneDto>? Milestones { get; init; }
}
