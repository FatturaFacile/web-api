// <copyright file="AssociationBallot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// An open or secret ballot during a meeting ("assoc_ballots").
/// </summary>
public sealed class AssociationBallot : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Status for a draft ballot.</summary>
    public const string DraftStatus = "draft";

    /// <summary>Status for an open ballot accepting votes.</summary>
    public const string OpenStatus = "open";

    /// <summary>Status for a closed ballot.</summary>
    public const string ClosedStatus = "closed";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the meeting identifier.</summary>
    public Guid MeetingId { get; set; }

    /// <summary>Gets or sets the optional agenda item identifier.</summary>
    public Guid? AgendaItemId { get; set; }

    /// <summary>Gets or sets the ballot question.</summary>
    public string Question { get; set; } = string.Empty;

    /// <summary>Gets or sets the JSON array of allowed voting options.</summary>
    public string OptionsJson { get; set; } = "[\"yes\",\"no\",\"abstain\"]";

    /// <summary>Gets or sets a value indicating whether the ballot is secret.</summary>
    public bool IsSecret { get; set; }

    /// <summary>Gets or sets the majority rule ("simple", "absolute", "qualified").</summary>
    public string MajorityRule { get; set; } = "simple";

    /// <summary>Gets or sets the optional qualified majority percentage.</summary>
    public decimal? QualifiedPercent { get; set; }

    /// <summary>Gets or sets the ballot status ("draft", "open", "closed").</summary>
    public string Status { get; set; } = DraftStatus;

    /// <summary>Gets or sets when the ballot was opened.</summary>
    public DateTime? OpenedAt { get; set; }

    /// <summary>Gets or sets when the ballot was closed.</summary>
    public DateTime? ClosedAt { get; set; }

    /// <summary>Gets or sets the JSON tally results after closing.</summary>
    public string? ResultsJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
