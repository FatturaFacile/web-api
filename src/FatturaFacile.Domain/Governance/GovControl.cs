// <copyright file="GovControl.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Governance;

/// <summary>
/// A control of the library (table "gov_controls"). It runs with a frequency and is tested periodically: every test sets
/// the last result and schedules the next one.
/// </summary>
public sealed class GovControl : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <summary>Maximum length of the framework reference.</summary>
    public const int FrameworkReferenceMaxLength = 120;

    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the version that stops concurrent changes from losing each other.</summary>
    public int LockVersion { get; }

    /// <summary>Gets or sets the progressive code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the type.</summary>
    public string ControlType { get; set; } = string.Empty;

    /// <summary>Gets or sets how often it runs.</summary>
    public string Frequency { get; set; } = string.Empty;

    /// <summary>Gets or sets the reference to a framework.</summary>
    public string? FrameworkReference { get; set; }

    /// <summary>Gets or sets the member who owns the control.</summary>
    public Guid? OwnerId { get; set; }

    /// <summary>Gets or sets the state.</summary>
    public string Status { get; set; } = GovControlStatuses.Draft;

    /// <summary>Gets or sets the date of the latest test.</summary>
    public DateOnly? LastTestedAt { get; set; }

    /// <summary>Gets or sets the result of the latest test.</summary>
    public string? LastTestResult { get; set; }

    /// <summary>Gets or sets the date the next test is due.</summary>
    public DateOnly? NextTestDueDate { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
