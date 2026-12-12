// <copyright file="SafetyDataSheetDelivery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// The record that a safety data sheet revision was sent, or could not be sent, with a delivery note (table "safety_data_sheet_deliveries").
/// There is one record per delivery note and revision.
/// </summary>
/// <param name="deliveryNoteId">The delivery note.</param>
/// <param name="safetyDataSheetVersionId">The sheet revision.</param>
/// <param name="contactId">The customer the delivery note is for.</param>
public sealed class SafetyDataSheetDelivery(Guid deliveryNoteId, Guid safetyDataSheetVersionId, Guid contactId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The status of a revision that went out.
    /// </summary>
    public const string Sent = "sent";

    /// <summary>
    /// The status of a revision that was not sent because the customer has no e-mail address.
    /// </summary>
    public const string Skipped = "skipped";

    /// <summary>
    /// The status of a revision whose mail failed.
    /// </summary>
    public const string Failed = "failed";

    /// <summary>
    /// The maximum length of an e-mail address.
    /// </summary>
    public const int EmailMaxLength = 255;

    /// <summary>
    /// The maximum length of an error message.
    /// </summary>
    public const int ErrorMaxLength = 1000;

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the delivery note.
    /// </summary>
    public Guid DeliveryNoteId { get; } = deliveryNoteId;

    /// <summary>
    /// Gets the sheet revision.
    /// </summary>
    public Guid SafetyDataSheetVersionId { get; } = safetyDataSheetVersionId;

    /// <summary>
    /// Gets the customer.
    /// </summary>
    public Guid ContactId { get; } = contactId;

    /// <summary>
    /// Gets the address the mail went to, if the customer had one.
    /// </summary>
    public string? Email { get; private set; }

    /// <summary>
    /// Gets the status: "sent", "skipped" or "failed".
    /// </summary>
    public string Status { get; private set; } = Failed;

    /// <summary>
    /// Gets why the revision was skipped or failed.
    /// </summary>
    public string? Error { get; private set; }

    /// <summary>
    /// Gets when the revision was sent (UTC); null unless the status is "sent".
    /// </summary>
    public DateTime? SentAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records the outcome of the attempt to send the revision.
    /// </summary>
    /// <param name="email">The address the mail went to.</param>
    /// <param name="status">The status.</param>
    /// <param name="error">Why it was skipped or failed.</param>
    /// <param name="sentAt">When it was sent; only kept for the "sent" status.</param>
    public void Record(string? email, string status, string? error, DateTime sentAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(status);
        Email = email;
        Status = status;
        Error = error is { Length: > ErrorMaxLength } ? error[..ErrorMaxLength] : error;
        SentAt = string.Equals(status, Sent, StringComparison.Ordinal) ? sentAt : null;
    }
}
