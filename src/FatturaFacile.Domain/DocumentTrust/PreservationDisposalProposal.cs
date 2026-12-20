// <copyright file="PreservationDisposalProposal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DocumentTrust;

/// <summary>The proposal to dispose of a preservation package whose retention is over; another person approves it before it is executed.</summary>
public sealed class PreservationDisposalProposal : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the package.</summary>
    public Guid PackageId { get; set; }

    /// <summary>Gets or sets the state, one of <see cref="PreservationProposalStatuses"/>.</summary>
    public string Status { get; set; } = PreservationProposalStatuses.Pending;

    /// <summary>Gets or sets the day the retention of the package ended.</summary>
    public DateOnly ExpiryDate { get; set; }

    /// <summary>Gets or sets the note of who proposed the disposal.</summary>
    public string? Note { get; set; }

    /// <summary>Gets or sets who proposed the disposal.</summary>
    public Guid ProposedBy { get; set; }

    /// <summary>Gets or sets when the disposal was proposed.</summary>
    public DateTime ProposedAt { get; set; }

    /// <summary>Gets or sets who approved or rejected the disposal.</summary>
    public Guid? DecidedBy { get; set; }

    /// <summary>Gets or sets when the disposal was approved or rejected.</summary>
    public DateTime? DecidedAt { get; set; }

    /// <summary>Gets or sets the note of who decided.</summary>
    public string? DecisionNote { get; set; }

    /// <summary>Gets or sets who executed the disposal.</summary>
    public Guid? ExecutedBy { get; set; }

    /// <summary>Gets or sets when the disposal was executed.</summary>
    public DateTime? ExecutedAt { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
