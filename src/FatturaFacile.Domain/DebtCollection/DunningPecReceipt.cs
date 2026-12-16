// <copyright file="DunningPecReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DebtCollection;

/// <summary>An acceptance or delivery receipt of a certified e-mail notice, the Laravel table "dc_pec_receipts".</summary>
public sealed class DunningPecReceipt : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the notice.</summary>
    public Guid NoticeId { get; set; }

    /// <summary>Gets or sets the kind, one of <see cref="PecReceiptKinds"/>.</summary>
    public string Kind { get; set; } = PecReceiptKinds.Acceptance;

    /// <summary>Gets or sets the Message-ID of the receipt.</summary>
    public string? MessageId { get; set; }

    /// <summary>Gets or sets when the receipt arrived.</summary>
    public DateTime ReceivedAt { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets the path of the stored receipt message.</summary>
    public string? AttachmentPath { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
