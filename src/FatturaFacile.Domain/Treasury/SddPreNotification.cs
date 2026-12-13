// <copyright file="SddPreNotification.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>The advance notice of one direct debit ("sdd_prenotifications").</summary>
public sealed class SddPreNotification : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the mandate.</summary>
    public Guid MandateId { get; set; }

    /// <summary>Gets or sets the receivable.</summary>
    public Guid ReceivableItemId { get; set; }

    /// <summary>Gets or sets the mandate reference at the time of the notice.</summary>
    public string MandateReference { get; set; } = string.Empty;

    /// <summary>Gets or sets the amount announced.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the collection date announced.</summary>
    public DateOnly CollectionDate { get; set; }

    /// <summary>Gets or sets the channel.</summary>
    public string Channel { get; set; } = SddNoticeChannels.Email;

    /// <summary>Gets or sets the e-mail address.</summary>
    public string? Recipient { get; set; }

    /// <summary>Gets or sets the outcome.</summary>
    public string Status { get; set; } = SddNoticeStatuses.Sent;

    /// <summary>Gets or sets the notice period of the mandate.</summary>
    public int NoticeDays { get; set; }

    /// <summary>Gets or sets the text of the notice.</summary>
    public string? Body { get; set; }

    /// <summary>Gets or sets why the delivery failed.</summary>
    public string? Error { get; set; }

    /// <summary>Gets or sets when the notice was given.</summary>
    public DateTime NotifiedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
