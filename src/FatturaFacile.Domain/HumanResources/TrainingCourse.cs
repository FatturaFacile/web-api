// <copyright file="TrainingCourse.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>A course of the training catalog.</summary>
public sealed class TrainingCourse : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code.</summary>
    public string CourseCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the category (safety, technical, leadership, compliance, onboarding).</summary>
    public string Category { get; set; } = "safety";

    /// <summary>Gets or sets the provider.</summary>
    public string Provider { get; set; } = "Internal Academy";

    /// <summary>Gets or sets the duration in hours.</summary>
    public decimal DurationHours { get; set; } = 8m;

    /// <summary>Gets or sets the cost of one participant.</summary>
    public decimal CostPerParticipant { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the months the course stays valid, or null for ever.</summary>
    public int? ValidityMonths { get; set; }

    /// <summary>Gets or sets a value indicating whether the course is a compliance duty.</summary>
    public bool IsMandatoryCompliance { get; set; }

    /// <summary>Gets or sets a value indicating whether the course can be assigned.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
