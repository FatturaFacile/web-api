// <copyright file="EbillTransmissionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// A transmission as the API returns it (Laravel "EbillTransmissionResource"). The XML payload is never part of it.
/// </summary>
public sealed record EbillTransmissionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the invoice.</summary>
    public Guid InvoiceId { get; init; }

    /// <summary>Gets the invoice number, only when the invoice was read.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? InvoiceNumber { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid? ContactId { get; init; }

    /// <summary>Gets the customer name, only when the customer was read.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CustomerName { get; init; }

    /// <summary>Gets the revised transmission.</summary>
    public Guid? SupersedesId { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the channel.</summary>
    public string? ChannelType { get; init; }

    /// <summary>Gets the number of attempts.</summary>
    public int AttemptCount { get; init; }

    /// <summary>Gets the Biller ID.</summary>
    public string BillerId { get; init; } = string.Empty;

    /// <summary>Gets the issuer.</summary>
    public Guid? IssuerSettingId { get; init; }

    /// <summary>Gets the participant id of the recipient.</summary>
    public string RecipientId { get; init; } = string.Empty;

    /// <summary>Gets the gateway transaction.</summary>
    public string? SixTransactionId { get; init; }

    /// <summary>Gets when the gateway accepted it.</summary>
    public DateTime? SubmissionTimestamp { get; init; }

    /// <summary>Gets when it was delivered.</summary>
    public DateTime? DeliveredAt { get; init; }

    /// <summary>Gets when it was approved.</summary>
    public DateTime? ApprovedAt { get; init; }

    /// <summary>Gets the scheduled payment date.</summary>
    public DateOnly? ScheduledPaymentDate { get; init; }

    /// <summary>Gets when it was rejected.</summary>
    public DateTime? RejectedAt { get; init; }

    /// <summary>Gets the rejection code.</summary>
    public string? RejectionCode { get; init; }

    /// <summary>Gets the rejection note.</summary>
    public string? RejectionReason { get; init; }

    /// <summary>Gets the error code.</summary>
    public string? ErrorCode { get; init; }

    /// <summary>Gets the error text.</summary>
    public string? ErrorDetails { get; init; }

    /// <summary>Gets when a retry is due.</summary>
    public DateTime? NextRetryAt { get; init; }

    /// <summary>Gets when it was paid.</summary>
    public DateTime? PaidAt { get; init; }

    /// <summary>Gets the settling bank entry.</summary>
    [JsonPropertyName("camt054_entry_id")]
    public string? Camt054EntryId { get; init; }

    /// <summary>Gets the value date of the settlement.</summary>
    public DateOnly? SettlementValueDate { get; init; }

    /// <summary>Gets the settled amount.</summary>
    public decimal SettledAmount { get; init; }

    /// <summary>Gets the amount discrepancy.</summary>
    public decimal? AmountDiscrepancy { get; init; }

    /// <summary>Gets when it was cancelled.</summary>
    public DateTime? CancelledAt { get; init; }

    /// <summary>Gets the invoice amount.</summary>
    public decimal InvoiceAmount { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the payload format.</summary>
    public string? EbinterfaceVersion { get; init; }

    /// <summary>Gets the SHA-256 of the XML.</summary>
    [JsonPropertyName("xml_sha256")]
    public string? XmlSha256 { get; init; }

    /// <summary>Gets the SHA-256 of the PDF.</summary>
    [JsonPropertyName("pdf_sha256")]
    public string? PdfSha256 { get; init; }

    /// <summary>Gets the size of the PDF.</summary>
    public int? PdfSizeBytes { get; init; }

    /// <summary>Gets a value indicating whether it can be recalled.</summary>
    public bool CanCancel { get; init; }

    /// <summary>Gets a value indicating whether it can be sent again.</summary>
    public bool CanRetry { get; init; }

    /// <summary>Gets a value indicating whether it can be revised.</summary>
    public bool CanRevise { get; init; }

    /// <summary>Gets the timeline, only when it was read.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<EbillTransmissionEventDto>? Events { get; init; }

    /// <summary>Gets when it was created.</summary>
    public DateTime? CreatedAt { get; init; }
}
