// <copyright file="ProjectMilestoneDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>A milestone of a project.</summary>
public sealed record ProjectMilestoneDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the phase.</summary>
    public Guid? PhaseId { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the date.</summary>
    public DateOnly MilestoneDate { get; init; }

    /// <summary>Gets the billing percentage.</summary>
    public decimal BillingPercentage { get; init; }

    /// <summary>Gets the billing amount.</summary>
    public decimal BillingAmount { get; init; }

    /// <summary>Gets a value indicating whether the milestone was reached.</summary>
    public bool IsCompleted { get; init; }

    /// <summary>Gets when the milestone was reached.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets a value indicating whether the milestone is billed.</summary>
    public bool IsBilled { get; init; }

    /// <summary>Gets the invoice.</summary>
    public Guid? InvoiceId { get; init; }
}
