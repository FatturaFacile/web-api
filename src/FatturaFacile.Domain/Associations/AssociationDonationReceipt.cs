// <copyright file="AssociationDonationReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>The numbered receipt of a donation; once issued it can only be cancelled.</summary>
public sealed class AssociationDonationReceipt : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the donation.</summary>
    public Guid DonationId { get; set; }

    /// <summary>Gets or sets the printed number.</summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>Gets or sets the year of the numbering.</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets the position in the numbering of the year.</summary>
    public int SequentialNumber { get; set; }

    /// <summary>Gets or sets the issue date.</summary>
    public DateOnly IssuedOn { get; set; }

    /// <summary>Gets or sets the amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the protected snapshot of the donor and of the gift at issue.</summary>
    public string HolderProtected { get; set; } = string.Empty;

    /// <summary>Gets or sets when the receipt was cancelled (UTC).</summary>
    public DateTime? CancelledAt { get; set; }

    /// <summary>Gets or sets why the receipt was cancelled.</summary>
    public string? CancellationReason { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
