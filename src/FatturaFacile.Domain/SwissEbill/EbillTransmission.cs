// <copyright file="EbillTransmission.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SwissEbill;

/// <summary>
/// One delivery of an invoice through the eBill network ("ebill_transmissions"). The status only changes through
/// <see cref="TransitionTo"/>, which refuses every move the lifecycle does not allow and returns the event of the trail.
/// </summary>
public sealed class EbillTransmission : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The code of a move the lifecycle does not allow.</summary>
    public const string InvalidTransition = "invalid_transition";

    /// <summary>The longest stored error code.</summary>
    public const int ErrorCodeMaxLength = 80;

    /// <summary>
    /// Initializes a new instance of the <see cref="EbillTransmission"/> class.
    /// </summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="issuerSettingId">The issuer that sends it.</param>
    /// <param name="idempotencyKey">The unique key of the submission.</param>
    /// <param name="billerId">The Biller ID.</param>
    /// <param name="recipientId">The participant id of the recipient.</param>
    /// <param name="invoiceAmount">The amount of the invoice.</param>
    /// <param name="currency">The currency of the invoice.</param>
    public EbillTransmission(Guid invoiceId, Guid? issuerSettingId, string idempotencyKey, string billerId, string recipientId, decimal invoiceAmount, string currency)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(idempotencyKey);
        ArgumentException.ThrowIfNullOrWhiteSpace(billerId);
        ArgumentException.ThrowIfNullOrWhiteSpace(recipientId);
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        InvoiceId = invoiceId;
        IssuerSettingId = issuerSettingId;
        IdempotencyKey = idempotencyKey;
        BillerId = billerId;
        RecipientId = recipientId;
        InvoiceAmount = invoiceAmount;
        Currency = currency;
    }

    private EbillTransmission()
    {
    }

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the invoice.</summary>
    public Guid InvoiceId { get; }

    /// <summary>Gets the customer.</summary>
    public Guid? ContactId { get; private set; }

    /// <summary>Gets the transmission this one revises.</summary>
    public Guid? SupersedesId { get; private set; }

    /// <summary>Gets the issuer that sends it.</summary>
    public Guid? IssuerSettingId { get; }

    /// <summary>Gets the status, one of <see cref="EbillTransmissionStatuses"/>.</summary>
    public string Status { get; private set; } = EbillTransmissionStatuses.Draft;

    /// <summary>Gets the channel, one of <see cref="EbillChannelTypes"/>.</summary>
    public string? ChannelType { get; private set; }

    /// <summary>Gets the unique key of the submission.</summary>
    public string IdempotencyKey { get; } = string.Empty;

    /// <summary>Gets how many times it was handed to the gateway since it was queued.</summary>
    public int AttemptCount { get; private set; }

    /// <summary>Gets the Biller ID.</summary>
    public string BillerId { get; } = string.Empty;

    /// <summary>Gets the participant id of the recipient.</summary>
    public string RecipientId { get; } = string.Empty;

    /// <summary>Gets the transaction identifier of the gateway.</summary>
    public string? SixTransactionId { get; private set; }

    /// <summary>Gets when the gateway accepted it.</summary>
    public DateTime? SubmissionTimestamp { get; private set; }

    /// <summary>Gets when it reached the e-banking.</summary>
    public DateTime? DeliveredAt { get; private set; }

    /// <summary>Gets when the debtor approved it.</summary>
    public DateTime? ApprovedAt { get; private set; }

    /// <summary>Gets the payment date the debtor chose.</summary>
    public DateOnly? ScheduledPaymentDate { get; private set; }

    /// <summary>Gets when the debtor rejected it.</summary>
    public DateTime? RejectedAt { get; private set; }

    /// <summary>Gets the reason code of the rejection, one of <see cref="EbillRejectionCodes"/>.</summary>
    public string? RejectionCode { get; private set; }

    /// <summary>Gets the note of the debtor.</summary>
    public string? RejectionReason { get; private set; }

    /// <summary>Gets the code of the last technical error.</summary>
    public string? ErrorCode { get; private set; }

    /// <summary>Gets the text of the last technical error.</summary>
    public string? ErrorDetails { get; private set; }

    /// <summary>Gets when an automatic retry is due; always empty while there is no job queue.</summary>
    public DateTime? NextRetryAt { get; private set; }

    /// <summary>Gets when it was paid.</summary>
    public DateTime? PaidAt { get; private set; }

    /// <summary>Gets the bank entry that settled it.</summary>
    public string? Camt054EntryId { get; private set; }

    /// <summary>Gets the value date of the settlement.</summary>
    public DateOnly? SettlementValueDate { get; private set; }

    /// <summary>Gets the settled amount; written by the camt.054 reconciliation.</summary>
    public decimal SettledAmount { get; }

    /// <summary>Gets the difference between the settled and the invoiced amount.</summary>
    public decimal? AmountDiscrepancy { get; }

    /// <summary>Gets when it was cancelled.</summary>
    public DateTime? CancelledAt { get; private set; }

    /// <summary>Gets the amount of the invoice.</summary>
    public decimal InvoiceAmount { get; }

    /// <summary>Gets the currency of the invoice.</summary>
    public string Currency { get; } = string.Empty;

    /// <summary>Gets the invoice format of the payload.</summary>
    public string? EbinterfaceVersion { get; private set; }

    /// <summary>Gets the XML handed to the network.</summary>
    public string? XmlPayload { get; private set; }

    /// <summary>Gets the SHA-256 of the XML.</summary>
    public string? XmlSha256 { get; private set; }

    /// <summary>Gets the SHA-256 of the courtesy PDF.</summary>
    public string? PdfSha256 { get; private set; }

    /// <summary>Gets the size of the courtesy PDF.</summary>
    public int? PdfSizeBytes { get; private set; }

    /// <summary>Gets the biller profile of the eBill hub that sends it.</summary>
    public Guid? BillerProfileId { get; private set; }

    /// <summary>Gets the fallback channel the invoice went through, one of the fallback channels of the eBill hub.</summary>
    public string? FallbackMethod { get; private set; }

    /// <summary>Gets when the fallback channel was used.</summary>
    public DateTime? FallbackExecutedAt { get; private set; }

    /// <summary>Gets the reference of the fallback delivery.</summary>
    public string? FallbackReference { get; private set; }

    /// <summary>Gets when the debtor opened the invoice.</summary>
    public DateTime? ViewedAt { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the biller profile of the eBill hub that sends the transmission.
    /// </summary>
    /// <param name="billerProfileId">The biller profile.</param>
    public void AssignBillerProfile(Guid billerProfileId) => BillerProfileId = billerProfileId;

    /// <summary>
    /// Records that the invoice went through the fallback channel instead of the eBill network.
    /// </summary>
    /// <param name="method">The fallback channel.</param>
    /// <param name="reference">The reference of the delivery.</param>
    /// <param name="at">When the channel was used.</param>
    public void RecordFallback(string method, string reference, DateTime at)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(method);
        ArgumentException.ThrowIfNullOrWhiteSpace(reference);
        FallbackMethod = method;
        FallbackReference = reference;
        FallbackExecutedAt = at;
    }

    /// <summary>
    /// Records that the debtor opened the invoice.
    /// </summary>
    /// <param name="at">When the invoice was opened.</param>
    public void RecordViewed(DateTime at) => ViewedAt ??= at;

    /// <summary>
    /// Sets who receives it and how.
    /// </summary>
    /// <param name="contactId">The customer.</param>
    /// <param name="channelType">The channel.</param>
    /// <param name="supersedesId">The transmission this one revises.</param>
    public void Address(Guid contactId, string channelType, Guid? supersedesId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(channelType);
        ContactId = contactId;
        ChannelType = channelType;
        SupersedesId = supersedesId;
    }

    /// <summary>
    /// Stores the payload that is handed to the network.
    /// </summary>
    /// <param name="version">The invoice format.</param>
    /// <param name="xml">The XML.</param>
    /// <param name="xmlSha256">The SHA-256 of the XML.</param>
    /// <param name="pdfSha256">The SHA-256 of the courtesy PDF.</param>
    /// <param name="pdfSizeBytes">The size of the courtesy PDF.</param>
    public void AttachPayload(string version, string xml, string xmlSha256, string? pdfSha256, int? pdfSizeBytes)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(version);
        ArgumentException.ThrowIfNullOrWhiteSpace(xml);
        ArgumentException.ThrowIfNullOrWhiteSpace(xmlSha256);
        EbinterfaceVersion = version;
        XmlPayload = xml;
        XmlSha256 = xmlSha256;
        PdfSha256 = pdfSha256;
        PdfSizeBytes = pdfSizeBytes;
    }

    /// <summary>
    /// Moves the transmission to a new status, stamps the column of that status and returns the event of the trail.
    /// </summary>
    /// <param name="status">The new status.</param>
    /// <param name="source">Who caused the move, one of <see cref="EbillEventSources"/>.</param>
    /// <param name="at">When it happened.</param>
    /// <param name="details">The data of the event.</param>
    /// <param name="eventType">The type of the event, the new status when not given.</param>
    /// <returns>The event to append.</returns>
    /// <exception cref="ConflictException">The lifecycle does not allow the move.</exception>
    public EbillTransmissionEvent TransitionTo(string status, string source, DateTime at, IReadOnlyDictionary<string, JsonElement>? details = null, string? eventType = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(status);
        var from = Status;
        if (!EbillTransmissionStatuses.CanTransition(from, status))
        {
            throw new ConflictException(InvalidTransition, $"An eBill transmission cannot move from {from} to {status}.");
        }

        Status = status;
        Stamp(status, at);
        return Event(eventType ?? status, source, at, from, status, details);
    }

    /// <summary>
    /// Builds an event of the trail of this transmission.
    /// </summary>
    /// <param name="eventType">The type.</param>
    /// <param name="source">Who caused it.</param>
    /// <param name="at">When it happened.</param>
    /// <param name="from">The status before.</param>
    /// <param name="to">The status after.</param>
    /// <param name="details">The data of the event.</param>
    /// <returns>The event to append.</returns>
    public EbillTransmissionEvent Event(string eventType, string source, DateTime at, string? from = null, string? to = null, IReadOnlyDictionary<string, JsonElement>? details = null)
    {
        var entry = new EbillTransmissionEvent(Id, eventType, source, at);
        entry.Describe(from, to, details);
        return entry;
    }

    /// <summary>
    /// Counts a hand-over to the gateway.
    /// </summary>
    public void RecordAttempt() => AttemptCount++;

    /// <summary>
    /// Stores the receipt of the gateway and clears the last error.
    /// </summary>
    /// <param name="transactionId">The transaction identifier.</param>
    /// <param name="submittedAt">When the gateway accepted it.</param>
    public void RecordReceipt(string transactionId, DateTime submittedAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(transactionId);
        SixTransactionId = transactionId;
        SubmissionTimestamp = submittedAt;
        ClearError();
    }

    /// <summary>
    /// Stores a technical error.
    /// </summary>
    /// <param name="code">The code, cut to <see cref="ErrorCodeMaxLength"/>.</param>
    /// <param name="details">The text.</param>
    public void RecordError(string code, string? details)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ErrorCode = code.Length > ErrorCodeMaxLength ? code[..ErrorCodeMaxLength] : code;
        ErrorDetails = details;
        NextRetryAt = null;
    }

    /// <summary>
    /// Forgets the attempts and the error before the transmission is sent again.
    /// </summary>
    public void ResetForRetry()
    {
        AttemptCount = 0;
        ClearError();
    }

    /// <summary>
    /// Stores the payment date of an approval.
    /// </summary>
    /// <param name="scheduledPaymentDate">The date.</param>
    public void RecordApproval(DateOnly? scheduledPaymentDate) => ScheduledPaymentDate = scheduledPaymentDate;

    /// <summary>
    /// Stores why the debtor rejected it.
    /// </summary>
    /// <param name="code">The reason code.</param>
    /// <param name="reason">The note.</param>
    public void RecordRejection(string code, string? reason)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        RejectionCode = code;
        RejectionReason = reason;
    }

    /// <summary>
    /// Stores the settlement the gateway reported.
    /// </summary>
    /// <param name="reference">The reference of the settlement.</param>
    /// <param name="valueDate">The value date.</param>
    public void RecordSettlement(string? reference, DateOnly valueDate)
    {
        Camt054EntryId = reference;
        SettlementValueDate = valueDate;
    }

    private void ClearError()
    {
        ErrorCode = null;
        ErrorDetails = null;
        NextRetryAt = null;
    }

    private void Stamp(string status, DateTime at)
    {
        SubmissionTimestamp ??= string.Equals(status, EbillTransmissionStatuses.Transmitted, StringComparison.Ordinal) ? at : null;
        DeliveredAt = string.Equals(status, EbillTransmissionStatuses.DeliveredToEbanking, StringComparison.Ordinal) ? at : DeliveredAt;
        ApprovedAt = string.Equals(status, EbillTransmissionStatuses.ApprovedByDebtor, StringComparison.Ordinal) ? at : ApprovedAt;
        RejectedAt = string.Equals(status, EbillTransmissionStatuses.RejectedByDebtor, StringComparison.Ordinal) ? at : RejectedAt;
        PaidAt = string.Equals(status, EbillTransmissionStatuses.PaidReconciled, StringComparison.Ordinal) ? at : PaidAt;
        CancelledAt = string.Equals(status, EbillTransmissionStatuses.Cancelled, StringComparison.Ordinal) ? at : CancelledAt;
    }
}
