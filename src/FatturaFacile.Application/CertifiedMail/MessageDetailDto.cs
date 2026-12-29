// <copyright file="MessageDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// The full message: envelope proof, signature, receipts, deadlines, attachments, preservation and timeline. It adds to the
/// inbox row.
/// </summary>
public sealed class MessageDetailDto : MessageDto
{
    /// <summary>Gets or sets the Message-ID.</summary>
    public string MessageId { get; set; } = string.Empty;

    /// <summary>Gets or sets the provider identifier.</summary>
    public string? PecMessageId { get; set; }

    /// <summary>Gets or sets the thread.</summary>
    public string? ThreadId { get; set; }

    /// <summary>Gets or sets the transport headers.</summary>
    public JsonElement? Headers { get; set; }

    /// <summary>Gets or sets the body.</summary>
    public string? BodyText { get; set; }

    /// <summary>Gets or sets the fiscal identifier.</summary>
    public string? TaxId { get; set; }

    /// <summary>Gets or sets the case number.</summary>
    public string? CaseReference { get; set; }

    /// <summary>Gets or sets the summary.</summary>
    public string? Summary { get; set; }

    /// <summary>Gets or sets the acknowledgement.</summary>
    public DateTime? AcknowledgedAt { get; set; }

    /// <summary>Gets or sets when it was taken in charge.</summary>
    public DateTime? TakenChargeAt { get; set; }

    /// <summary>Gets or sets the daticert.</summary>
    public JsonElement? Daticert { get; set; }

    /// <summary>Gets or sets the signature.</summary>
    public JsonElement? Signature { get; set; }

    /// <summary>Gets or sets the checksums.</summary>
    public HashesDto Hashes { get; set; } = new();

    /// <summary>Gets or sets the receipts.</summary>
    public IReadOnlyList<ReceiptDto> Receipts { get; set; } = [];

    /// <summary>Gets or sets the deadlines.</summary>
    public IReadOnlyList<DeadlineDto> Deadlines { get; set; } = [];

    /// <summary>Gets or sets the attachments.</summary>
    public IReadOnlyList<AttachmentDto> Attachments { get; set; } = [];

    /// <summary>Gets or sets the preservation.</summary>
    public PreservationDto Preservation { get; set; } = new();

    /// <summary>Gets or sets the timeline.</summary>
    public IReadOnlyList<TimelineStepDto> Timeline { get; set; } = [];
}
