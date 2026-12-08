// <copyright file="SdiReceiptNotification.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sdi;

/// <summary>
/// A receipt SDI sent for an envelope ("sdi_notifications").
/// </summary>
/// <param name="fpaDocumentId">The envelope.</param>
/// <param name="notificationType">The receipt code, see <see cref="SdiNotificationTypes"/>.</param>
public sealed class SdiReceiptNotification(Guid fpaDocumentId, string notificationType) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the envelope.</summary>
    public Guid FpaDocumentId { get; } = fpaDocumentId;

    /// <summary>Gets the receipt code.</summary>
    public string NotificationType { get; } = notificationType;

    /// <summary>Gets the identifier SDI assigned to the file.</summary>
    public string? SdiIdentifier { get; private set; }

    /// <summary>Gets the identifier of the message.</summary>
    public string? SdiMessageId { get; private set; }

    /// <summary>Gets the outcome code.</summary>
    public string? OutcomeCode { get; private set; }

    /// <summary>Gets the errors as a JSON array.</summary>
    public string? ErrorCodes { get; private set; }

    /// <summary>Gets the storage path of the receipt.</summary>
    public string? RawXmlPath { get; private set; }

    /// <summary>Gets when the receipt arrived.</summary>
    public DateTime? ReceivedAt { get; private set; }

    /// <summary>Gets when the receipt was processed.</summary>
    public DateTime? ProcessedAt { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records what the receipt says.
    /// </summary>
    /// <param name="sdiIdentifier">The identifier of the file.</param>
    /// <param name="messageId">The identifier of the message.</param>
    /// <param name="outcome">The outcome code.</param>
    /// <param name="errors">The errors as a JSON array.</param>
    public void SetContent(string? sdiIdentifier, string? messageId, string? outcome, string? errors)
    {
        SdiIdentifier = sdiIdentifier;
        SdiMessageId = messageId;
        OutcomeCode = outcome;
        ErrorCodes = errors;
    }

    /// <summary>
    /// Records where the receipt is kept and when it was processed.
    /// </summary>
    /// <param name="path">The storage path.</param>
    /// <param name="at">The instant.</param>
    public void MarkProcessed(string path, DateTime at)
    {
        RawXmlPath = path;
        ReceivedAt = at;
        ProcessedAt = at;
    }
}
