// <copyright file="QmcEightDReport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.QualityMaintenance;

/// <summary>An 8D problem solving report: the data of each discipline is kept as JSON.</summary>
public sealed class QmcEightDReport : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the number.</summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the origin.</summary>
    public string Origin { get; set; } = "other";

    /// <summary>Gets or sets the kind.</summary>
    public string Kind { get; set; } = "corrective";

    /// <summary>Gets or sets the discipline the report is at (1 to 8).</summary>
    public int CurrentDiscipline { get; set; } = 1;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = "open";

    /// <summary>Gets or sets the team leader.</summary>
    public Guid? LeaderId { get; set; }

    /// <summary>Gets or sets the target date.</summary>
    public DateOnly? TargetDate { get; set; }

    /// <summary>Gets or sets the team of D1 (JSON).</summary>
    public string? Team { get; set; }

    /// <summary>Gets or sets the problem description of D2 (JSON).</summary>
    public string? Problem { get; set; }

    /// <summary>Gets or sets the containment of D3 (JSON).</summary>
    public string? Containment { get; set; }

    /// <summary>Gets or sets the root cause of D4 (JSON).</summary>
    public string? RootCause { get; set; }

    /// <summary>Gets or sets the notes of D5.</summary>
    public string? CorrectiveNotes { get; set; }

    /// <summary>Gets or sets the notes of D6.</summary>
    public string? ValidationNotes { get; set; }

    /// <summary>Gets or sets the prevention list of D7 (JSON).</summary>
    public string? Prevention { get; set; }

    /// <summary>Gets or sets the closure of D8 (JSON).</summary>
    public string? Closure { get; set; }

    /// <summary>Gets or sets when the effectiveness was checked.</summary>
    public DateTime? EffectivenessVerifiedAt { get; set; }

    /// <summary>Gets or sets the effectiveness result.</summary>
    public string? EffectivenessResult { get; set; }

    /// <summary>Gets or sets the effectiveness notes.</summary>
    public string? EffectivenessNotes { get; set; }

    /// <summary>Gets or sets who opened the report.</summary>
    public Guid? OpenedBy { get; set; }

    /// <summary>Gets or sets when the report was closed.</summary>
    public DateTime? ClosedAt { get; set; }

    /// <summary>Gets or sets when the report was cancelled.</summary>
    public DateTime? CancelledAt { get; set; }

    /// <summary>Gets or sets why the report was cancelled.</summary>
    public string? CancelReason { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
