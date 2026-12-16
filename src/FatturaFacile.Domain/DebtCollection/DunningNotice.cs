// <copyright file="DunningNotice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DebtCollection;

/// <summary>A dunning notice, reminder or messa in mora, sent to a customer for one or more open items; the Laravel table "dc_notices".</summary>
public sealed class DunningNotice : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the number, "DC-yyyy-nnnnnn".</summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>Gets or sets the kind, one of <see cref="DunningNoticeKinds"/>.</summary>
    public string Kind { get; set; } = DunningNoticeKinds.Reminder;

    /// <summary>Gets or sets the dunning level, 0 to 3.</summary>
    public int Level { get; set; }

    /// <summary>Gets or sets the customer.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the jurisdiction, one of <see cref="DebtJurisdictions"/>.</summary>
    public string Jurisdiction { get; set; } = DebtJurisdictions.Italy;

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the overdue amount.</summary>
    public decimal Principal { get; set; }

    /// <summary>Gets or sets the late-payment interest.</summary>
    public decimal Interest { get; set; }

    /// <summary>Gets or sets the dunning fee.</summary>
    public decimal Fee { get; set; }

    /// <summary>Gets or sets the total to pay.</summary>
    public decimal Total { get; set; }

    /// <summary>Gets or sets the date of issue.</summary>
    public DateOnly IssuedOn { get; set; }

    /// <summary>Gets or sets the new due date the notice grants.</summary>
    public DateOnly? NewDueDate { get; set; }

    /// <summary>Gets or sets the channel, one of <see cref="DunningChannels"/>.</summary>
    public string Channel { get; set; } = DunningChannels.Email;

    /// <summary>Gets or sets the status, one of <see cref="DunningNoticeStatuses"/>.</summary>
    public string Status { get; set; } = DunningNoticeStatuses.Draft;

    /// <summary>Gets or sets the language of the text.</summary>
    public string Locale { get; set; } = DunningTemplateCodes.DefaultLocale;

    /// <summary>Gets or sets the subject.</summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>Gets or sets the text.</summary>
    public string? Body { get; set; }

    /// <summary>Gets or sets the batch the notice was queued in.</summary>
    public Guid? BatchId { get; set; }

    /// <summary>Gets or sets the Message-ID of the certified e-mail, used to match its receipts.</summary>
    public string? PecMessageId { get; set; }

    /// <summary>Gets or sets when the notice was sent.</summary>
    public DateTime? SentAt { get; set; }

    /// <summary>Gets or sets the error of the last failed attempt.</summary>
    public string? Error { get; set; }

    /// <summary>Gets or sets the number of delivery attempts.</summary>
    public int Attempts { get; set; }

    /// <summary>Gets or sets the open item that carries the interest and fees charged with the notice.</summary>
    public Guid? ChargeReceivableItemId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
