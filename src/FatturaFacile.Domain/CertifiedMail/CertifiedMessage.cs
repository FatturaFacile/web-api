// <copyright file="CertifiedMessage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CertifiedMail;

/// <summary>
/// A certified message with its preserved envelope, reading, links and workflow ("certified_messages").
/// </summary>
public sealed class CertifiedMessage : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the mailbox.</summary>
    public Guid AccountId { get; set; }

    /// <summary>Gets or sets the Message-ID.</summary>
    public string MessageId { get; set; } = string.Empty;

    /// <summary>Gets or sets the provider identifier.</summary>
    public string? PecMessageId { get; set; }

    /// <summary>Gets or sets the thread identifier.</summary>
    public string? ThreadId { get; set; }

    /// <summary>Gets or sets the direction.</summary>
    public string Direction { get; set; } = CertifiedMailVocabulary.Inbound;

    /// <summary>Gets or sets the provider type.</summary>
    public string ProviderType { get; set; } = CertifiedMailVocabulary.PecIt;

    /// <summary>Gets or sets the subject.</summary>
    public string? Subject { get; set; }

    /// <summary>Gets or sets the sender.</summary>
    public string? FromAddress { get; set; }

    /// <summary>Gets or sets the recipients as JSON.</summary>
    public string ToAddresses { get; set; } = "[]";

    /// <summary>Gets or sets the date written by the sender.</summary>
    public DateTime? SentAt { get; set; }

    /// <summary>Gets or sets the legal date of delivery.</summary>
    public DateTime? ReceivedAt { get; set; }

    /// <summary>Gets or sets the transport headers as JSON.</summary>
    public string? Headers { get; set; }

    /// <summary>Gets or sets the body text.</summary>
    public string? BodyText { get; set; }

    /// <summary>Gets or sets the IMAP UID.</summary>
    public long? ImapUid { get; set; }

    /// <summary>Gets or sets the stored raw message.</summary>
    public string? EmlPath { get; set; }

    /// <summary>Gets or sets the checksum of the raw message.</summary>
    public string? EmlSha256 { get; set; }

    /// <summary>Gets or sets the stored original message.</summary>
    public string? PostacertPath { get; set; }

    /// <summary>Gets or sets the checksum of the original message.</summary>
    public string? PostacertSha256 { get; set; }

    /// <summary>Gets or sets the stored daticert.xml.</summary>
    public string? DaticertPath { get; set; }

    /// <summary>Gets or sets the checksum of daticert.xml.</summary>
    public string? DaticertSha256 { get; set; }

    /// <summary>Gets or sets the daticert content as JSON.</summary>
    public string? Daticert { get; set; }

    /// <summary>Gets or sets the stored signature.</summary>
    public string? SignaturePath { get; set; }

    /// <summary>Gets or sets the checksum of the signature.</summary>
    public string? SignatureSha256 { get; set; }

    /// <summary>Gets or sets the signature verdict.</summary>
    public string SignatureStatus { get; set; } = CertifiedMailVocabulary.SignatureMissing;

    /// <summary>Gets or sets the signature details as JSON.</summary>
    public string? SignatureDetails { get; set; }

    /// <summary>Gets or sets the language.</summary>
    public string? Language { get; set; }

    /// <summary>Gets or sets the kind of act.</summary>
    public string ActCategory { get; set; } = CertifiedMailVocabulary.OrdinaryCommunication;

    /// <summary>Gets or sets the confidence of the reading.</summary>
    public decimal Confidence { get; set; }

    /// <summary>Gets or sets the issuing authority.</summary>
    public string? IssuingAuthority { get; set; }

    /// <summary>Gets or sets the first fiscal identifier.</summary>
    public string? TaxId { get; set; }

    /// <summary>Gets or sets the case or protocol number.</summary>
    public string? CaseReference { get; set; }

    /// <summary>Gets or sets the largest amount.</summary>
    public decimal? Amount { get; set; }

    /// <summary>Gets or sets the currency of the amount.</summary>
    public string? Currency { get; set; }

    /// <summary>Gets or sets the summary.</summary>
    public string? Summary { get; set; }

    /// <summary>Gets or sets the linked customer.</summary>
    public Guid? CustomerId { get; set; }

    /// <summary>Gets or sets the linked supplier.</summary>
    public Guid? SupplierId { get; set; }

    /// <summary>Gets or sets the linked employee.</summary>
    public Guid? EmployeeId { get; set; }

    /// <summary>Gets or sets the linked legal case.</summary>
    public Guid? LegalCaseId { get; set; }

    /// <summary>Gets or sets the linked project.</summary>
    public Guid? ProjectId { get; set; }

    /// <summary>Gets or sets the how the link was made.</summary>
    public string? LinkMethod { get; set; }

    /// <summary>Gets or sets the triage status.</summary>
    public string TriageStatus { get; set; } = CertifiedMailVocabulary.Unassigned;

    /// <summary>Gets or sets the person in charge.</summary>
    public Guid? AssignedUserId { get; set; }

    /// <summary>Gets or sets the role in charge.</summary>
    public string? AssignedRole { get; set; }

    /// <summary>Gets or sets the when it was taken in charge.</summary>
    public DateTime? TakenChargeAt { get; set; }

    /// <summary>Gets or sets the who acknowledged.</summary>
    public Guid? AcknowledgedBy { get; set; }

    /// <summary>Gets or sets the when it was acknowledged.</summary>
    public DateTime? AcknowledgedAt { get; set; }

    /// <summary>Gets or sets the escalation level.</summary>
    public int EscalationLevel { get; set; }

    /// <summary>Gets or sets the last escalation.</summary>
    public DateTime? EscalatedAt { get; set; }

    /// <summary>Gets or sets the most urgent open deadline.</summary>
    public string? UrgencyLevel { get; set; }

    /// <summary>Gets or sets the nearest open deadline.</summary>
    public DateTime? NextDueAt { get; set; }

    /// <summary>Gets or sets the latest receipt type.</summary>
    public string? ReceiptStatus { get; set; }

    /// <summary>Gets or sets the preservation state.</summary>
    public string PreservationState { get; set; } = CertifiedMailVocabulary.PreservationNone;

    /// <summary>Gets or sets the preservation batch.</summary>
    public Guid? PreservationBatchId { get; set; }

    /// <summary>Gets or sets the preservation instant.</summary>
    public DateTime? PreservedAt { get; set; }

    /// <summary>Gets or sets the preservation checksum.</summary>
    public string? PreservationHash { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
