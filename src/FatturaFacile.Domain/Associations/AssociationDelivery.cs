// <copyright file="AssociationDelivery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>One attempt to deliver a notice or minutes to a person: the proof of the call.</summary>
public sealed class AssociationDelivery : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The notice of a meeting.</summary>
    public const string MeetingNoticeSubject = "meeting_notice";

    /// <summary>A copy of the minutes of a meeting.</summary>
    public const string MinutesSubject = "minutes";

    /// <summary>The letter channel.</summary>
    public const string LetterChannel = "letter";

    /// <summary>A printed letter.</summary>
    public const string PrintedStatus = "printed";

    /// <summary>The status of a send to a person without an address on the channel.</summary>
    public const string NoRecipientStatus = "no_recipient";

    /// <summary>Gets the company.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets what was delivered.</summary>
    public string SubjectType { get; set; } = string.Empty;

    /// <summary>Gets or sets the delivered record.</summary>
    public Guid SubjectId { get; set; }

    /// <summary>Gets or sets the person.</summary>
    public Guid MemberId { get; set; }

    /// <summary>Gets or sets the channel.</summary>
    public string Channel { get; set; } = string.Empty;

    /// <summary>Gets or sets the protected address.</summary>
    public string? RecipientProtected { get; set; }

    /// <summary>Gets or sets the delivery driver.</summary>
    public string? Driver { get; set; }

    /// <summary>Gets or sets the outcome.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets the reference of the provider.</summary>
    public string? ProviderReference { get; set; }

    /// <summary>Gets or sets the failure.</summary>
    public string? Error { get; set; }

    /// <summary>Gets or sets who sent it.</summary>
    public Guid? SentBy { get; set; }

    /// <summary>Gets or sets when it was attempted (UTC).</summary>
    public DateTime AttemptedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
