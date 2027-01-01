// <copyright file="ConsortiumMember.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The consortium member.</summary>
public sealed class ConsortiumMember : OptimizationRecord
{
    /// <summary>Gets or sets the consortium id.</summary>
    public Guid ConsortiumId { get; set; }

    /// <summary>Gets or sets the member tenant id.</summary>
    public Guid MemberTenantId { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = OptimizationVocabulary.MemberInvited;

    /// <summary>Gets or sets the share pct.</summary>
    public decimal? SharePct { get; set; }

    /// <summary>Gets or sets a value indicating whether is coordinator.</summary>
    public bool IsCoordinator { get; set; }

    /// <summary>Gets or sets the invited by.</summary>
    public Guid? InvitedBy { get; set; }

    /// <summary>Gets or sets the invited at.</summary>
    public DateTime? InvitedAt { get; set; }

    /// <summary>Gets or sets the consented by.</summary>
    public Guid? ConsentedBy { get; set; }

    /// <summary>Gets or sets the consented at.</summary>
    public DateTime? ConsentedAt { get; set; }

    /// <summary>Gets or sets the withdrawn at.</summary>
    public DateTime? WithdrawnAt { get; set; }
}
