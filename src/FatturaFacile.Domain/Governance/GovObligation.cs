// <copyright file="GovObligation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Governance;

/// <summary>
/// An entry of the compliance calendar (table "gov_obligations"): a requirement to fulfil by a due date, once or on a
/// recurrence.
/// </summary>
public sealed class GovObligation : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <summary>Days of notice when none is given.</summary>
    public const int DefaultReminderDays = 30;

    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the version that stops concurrent changes from losing each other.</summary>
    public int LockVersion { get; }

    /// <summary>Gets or sets the template it was seeded from.</summary>
    public string? TemplateKey { get; set; }

    /// <summary>Gets or sets the framework.</summary>
    public string Framework { get; set; } = string.Empty;

    /// <summary>Gets or sets the jurisdiction.</summary>
    public string Jurisdiction { get; set; } = string.Empty;

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the legal reference.</summary>
    public string? LegalReference { get; set; }

    /// <summary>Gets or sets how often it recurs.</summary>
    public string Recurrence { get; set; } = string.Empty;

    /// <summary>Gets or sets the next due date.</summary>
    public DateOnly DueDate { get; set; }

    /// <summary>Gets or sets the days of notice before the due date.</summary>
    public int ReminderDays { get; set; } = DefaultReminderDays;

    /// <summary>Gets or sets the member who owns it.</summary>
    public Guid? OwnerId { get; set; }

    /// <summary>Gets or sets the state.</summary>
    public string Status { get; set; } = GovObligationStatuses.Pending;

    /// <summary>Gets or sets the day of the last fulfilment.</summary>
    public DateOnly? LastCompletedAt { get; set; }

    /// <summary>Gets or sets who fulfilled it last.</summary>
    public Guid? LastCompletedBy { get; set; }

    /// <summary>Gets or sets the evidence document.</summary>
    public Guid? EvidenceDocumentId { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
