// <copyright file="SdiInvoiceMetadata.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sdi;

/// <summary>
/// The SDI state of a sales invoice ("invoice_sdi_metadata"), one row per invoice.
/// </summary>
/// <param name="invoiceId">The invoice.</param>
public sealed class SdiInvoiceMetadata(Guid invoiceId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The default transmission format.</summary>
    public const string DefaultFormat = "FPR12";

    private static readonly TimeSpan StaleClaimAfter = TimeSpan.FromMinutes(15);

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the invoice.</summary>
    public Guid InvoiceId { get; } = invoiceId;

    /// <summary>Gets the transmission format.</summary>
    public string TransmissionFormat { get; private set; } = DefaultFormat;

    /// <summary>Gets the identifier of the transmission.</summary>
    public string? SdiIdentifier { get; private set; }

    /// <summary>Gets the status, see <see cref="SdiInvoiceStatuses"/>.</summary>
    public string SdiStatus { get; private set; } = SdiInvoiceStatuses.Draft;

    /// <summary>Gets the file name.</summary>
    public string? FileName { get; private set; }

    /// <summary>Gets the file.</summary>
    public string? XmlContent { get; private set; }

    /// <summary>Gets when the file was sent.</summary>
    public DateTime? SentAt { get; private set; }

    /// <summary>Gets when the file was delivered.</summary>
    public DateTime? DeliveredAt { get; private set; }

    /// <summary>Gets when a request took the invoice to send it.</summary>
    public DateTime? TransmissionClaimedAt { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Keeps a generated, not yet sent file.
    /// </summary>
    /// <param name="format">The transmission format.</param>
    /// <param name="fileName">The file name.</param>
    /// <param name="xml">The file.</param>
    public void RecordGenerated(string format, string fileName, string xml)
    {
        TransmissionFormat = format;
        SdiStatus = SdiInvoiceStatuses.Generated;
        FileName = fileName;
        XmlContent = xml;
    }

    /// <summary>
    /// Keeps a file generated for review: the invoice stays a draft for SDI.
    /// </summary>
    /// <param name="format">The transmission format.</param>
    /// <param name="fileName">The file name.</param>
    /// <param name="xml">The file.</param>
    public void RecordDraft(string format, string fileName, string xml)
    {
        RecordGenerated(format, fileName, xml);
        SdiStatus = SdiInvoiceStatuses.Draft;
    }

    /// <summary>
    /// Tells whether SDI already has the file or is receiving it, so that it cannot be sent again. A claim left behind by
    /// a request that died before the channel answered is taken over once it is stale.
    /// </summary>
    /// <param name="now">The current instant.</param>
    /// <returns><see langword="true"/> when the invoice cannot be sent.</returns>
    public bool IsAlreadyTransmitted(DateTime now) =>
        SdiInvoiceStatuses.IsLocked(SdiStatus)
        && (!string.Equals(SdiStatus, SdiInvoiceStatuses.Sending, StringComparison.Ordinal) || SdiIdentifier is not null || IsBeingSent(now));

    /// <summary>
    /// Tells whether another request is sending the invoice right now.
    /// </summary>
    /// <param name="now">The current instant.</param>
    /// <returns><see langword="true"/> for a recent claim that has no answer yet.</returns>
    public bool IsBeingSent(DateTime now) =>
        string.Equals(SdiStatus, SdiInvoiceStatuses.Sending, StringComparison.Ordinal)
        && SdiIdentifier is null
        && TransmissionClaimedAt is { } claimed
        && claimed >= now - StaleClaimAfter;

    /// <summary>
    /// Takes the invoice for a transmission.
    /// </summary>
    /// <param name="format">The transmission format.</param>
    /// <param name="fileName">The file name.</param>
    /// <param name="at">The instant.</param>
    public void Claim(string format, string fileName, DateTime at)
    {
        TransmissionFormat = format;
        SdiStatus = SdiInvoiceStatuses.Sending;
        SdiIdentifier = null;
        FileName = fileName;
        TransmissionClaimedAt = at;
    }

    /// <summary>
    /// Records the acceptance of the file by the channel.
    /// </summary>
    /// <param name="sdiIdentifier">The identifier of the transmission.</param>
    /// <param name="xml">The file.</param>
    /// <param name="at">The instant.</param>
    public void RecordSent(string sdiIdentifier, string xml, DateTime at)
    {
        SdiStatus = SdiInvoiceStatuses.Sending;
        SdiIdentifier = sdiIdentifier;
        XmlContent = xml;
        SentAt = at;
        DeliveredAt = null;
        TransmissionClaimedAt = null;
    }

    /// <summary>
    /// Records a refused transmission.
    /// </summary>
    /// <param name="xml">The file.</param>
    public void RecordFailure(string xml)
    {
        SdiStatus = SdiInvoiceStatuses.Failed;
        XmlContent = xml;
        TransmissionClaimedAt = null;
    }

    /// <summary>
    /// Marks the invoice as rejected, so that it may be sent again.
    /// </summary>
    public void MarkRejected()
    {
        SdiStatus = SdiInvoiceStatuses.Rejected;
        TransmissionClaimedAt = null;
    }
}
