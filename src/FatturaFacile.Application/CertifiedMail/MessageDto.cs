// <copyright file="MessageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// A row of the certified inbox.
/// </summary>
public class MessageDto
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the mailbox.</summary>
    public Guid AccountId { get; set; }

    /// <summary>Gets or sets the mailbox name.</summary>
    public string? AccountName { get; set; }

    /// <summary>Gets or sets the direction.</summary>
    public string Direction { get; set; } = string.Empty;

    /// <summary>Gets or sets the provider type.</summary>
    public string ProviderType { get; set; } = string.Empty;

    /// <summary>Gets or sets the subject.</summary>
    public string? Subject { get; set; }

    /// <summary>Gets or sets the sender.</summary>
    public string? FromAddress { get; set; }

    /// <summary>Gets or sets the recipients.</summary>
    public IReadOnlyList<string> ToAddresses { get; set; } = [];

    /// <summary>Gets or sets the delivery.</summary>
    public DateTime? ReceivedAt { get; set; }

    /// <summary>Gets or sets the sent.</summary>
    public DateTime? SentAt { get; set; }

    /// <summary>Gets or sets the kind of act.</summary>
    public string ActCategory { get; set; } = string.Empty;

    /// <summary>Gets or sets the confidence.</summary>
    public decimal Confidence { get; set; }

    /// <summary>Gets or sets the language.</summary>
    public string? Language { get; set; }

    /// <summary>Gets or sets the authority.</summary>
    public string? IssuingAuthority { get; set; }

    /// <summary>Gets or sets the amount.</summary>
    public decimal? Amount { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string? Currency { get; set; }

    /// <summary>Gets or sets the signature verdict.</summary>
    public string SignatureStatus { get; set; } = string.Empty;

    /// <summary>Gets or sets the latest receipt.</summary>
    public string? ReceiptStatus { get; set; }

    /// <summary>Gets or sets the triage status.</summary>
    public string TriageStatus { get; set; } = string.Empty;

    /// <summary>Gets or sets the person in charge.</summary>
    public AssignedUserDto? AssignedUser { get; set; }

    /// <summary>Gets or sets the role in charge.</summary>
    public string? AssignedRole { get; set; }

    /// <summary>Gets or sets the linked record.</summary>
    public LinkedEntityDto? LinkedEntity { get; set; }

    /// <summary>Gets or sets the urgency.</summary>
    public string? UrgencyLevel { get; set; }

    /// <summary>Gets or sets the nearest deadline.</summary>
    public DateTime? NextDueAt { get; set; }

    /// <summary>Gets or sets the escalation level.</summary>
    public int EscalationLevel { get; set; }

    /// <summary>Gets or sets a value indicating whether escalated and not taken in charge.</summary>
    public bool IsEscalated { get; set; }

    /// <summary>Gets or sets the preservation state.</summary>
    public string PreservationState { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether there are attachments.</summary>
    public bool HasAttachments { get; set; }
}
