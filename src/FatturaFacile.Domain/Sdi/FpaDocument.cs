// <copyright file="FpaDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sdi;

/// <summary>
/// The envelope of an electronic invoice file, outbound or inbound ("fpa_documents").
/// </summary>
/// <param name="direction">The direction, see <see cref="FpaDirections"/>.</param>
/// <param name="formatTransmission">The transmission format (FPR12, FPA12 or FSM10).</param>
/// <param name="documentType">The FatturaPA document type.</param>
public sealed class FpaDocument(string direction, string formatTransmission, string documentType) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of short texts.</summary>
    public const int TextMaxLength = 255;

    /// <summary>The longest document number kept.</summary>
    public const int NumberMaxLength = 50;

    /// <summary>The maximum length of codes.</summary>
    public const int CodeMaxLength = 30;

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the sales invoice of an outbound envelope.</summary>
    public Guid? InvoiceId { get; private set; }

    /// <summary>Gets the supplier invoice of an inbound envelope.</summary>
    public Guid? PassiveInvoiceId { get; private set; }

    /// <summary>Gets the rejected envelope this one corrects.</summary>
    public Guid? ParentFpaDocumentId { get; private set; }

    /// <summary>Gets the direction.</summary>
    public string Direction { get; } = direction;

    /// <summary>Gets the transmission format.</summary>
    public string FormatTransmission { get; private set; } = formatTransmission;

    /// <summary>Gets the FatturaPA document type.</summary>
    public string DocumentType { get; private set; } = documentType;

    /// <summary>Gets the number of the document.</summary>
    public string? DocumentNumber { get; private set; }

    /// <summary>Gets the date of the document.</summary>
    public DateOnly? DocumentDate { get; private set; }

    /// <summary>Gets the identifier SDI assigned.</summary>
    public string? SdiIdentifier { get; private set; }

    /// <summary>Gets the name of the file.</summary>
    public string? FileName { get; private set; }

    /// <summary>Gets the ProgressivoInvio.</summary>
    public string? TransmissionProgressive { get; private set; }

    /// <summary>Gets the recipient code.</summary>
    public string? RecipientCode { get; private set; }

    /// <summary>Gets the certified address of the recipient.</summary>
    public string? RecipientPec { get; private set; }

    /// <summary>Gets the status, see <see cref="FpaStatuses"/>.</summary>
    public string Status { get; private set; } = FpaStatuses.Draft;

    /// <summary>Gets the storage path of the XML file.</summary>
    public string? XmlStoragePath { get; private set; }

    /// <summary>Gets the storage path of the signed file.</summary>
    public string? SignedStoragePath { get; }

    /// <summary>Gets the SHA-256 of the XML file.</summary>
    public string? Sha256Hash { get; private set; }

    /// <summary>Gets the validation or rejection errors as a JSON array.</summary>
    public string? ValidationErrors { get; private set; }

    /// <summary>Gets when the file was transmitted.</summary>
    public DateTime? TransmittedAt { get; private set; }

    /// <summary>Gets when SDI rejected the file.</summary>
    public DateTime? RejectedAt { get; private set; }

    /// <summary>Gets the end of the resubmission window.</summary>
    public DateTime? ResubmissionDeadlineAt { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Links the envelope to its source documents.
    /// </summary>
    /// <param name="invoiceId">The sales invoice, if any.</param>
    /// <param name="passiveInvoiceId">The supplier invoice, if any.</param>
    public void LinkSources(Guid? invoiceId, Guid? passiveInvoiceId)
    {
        InvoiceId = invoiceId;
        PassiveInvoiceId = passiveInvoiceId;
    }

    /// <summary>
    /// Links the envelope to the rejected one it corrects.
    /// </summary>
    /// <param name="parentId">The rejected envelope.</param>
    public void LinkParent(Guid parentId) => ParentFpaDocumentId = parentId;

    /// <summary>
    /// Sets the identity of the document.
    /// </summary>
    /// <param name="formatTransmission">The transmission format.</param>
    /// <param name="documentType">The document type.</param>
    /// <param name="number">The number.</param>
    /// <param name="date">The date.</param>
    public void Describe(string formatTransmission, string documentType, string? number, DateOnly? date)
    {
        FormatTransmission = formatTransmission;
        DocumentType = documentType;
        DocumentNumber = number is { Length: > NumberMaxLength } ? number[..NumberMaxLength] : number;
        DocumentDate = date;
    }

    /// <summary>
    /// Names the file.
    /// </summary>
    /// <param name="fileName">The file name.</param>
    /// <param name="progressive">The ProgressivoInvio.</param>
    public void NameFile(string? fileName, string? progressive)
    {
        FileName = fileName;
        TransmissionProgressive = progressive;
    }

    /// <summary>
    /// Sets the recipient.
    /// </summary>
    /// <param name="code">The recipient code.</param>
    /// <param name="pec">The certified address.</param>
    public void SetRecipient(string? code, string? pec)
    {
        RecipientCode = code;
        RecipientPec = pec;
    }

    /// <summary>
    /// Records where the XML file is kept.
    /// </summary>
    /// <param name="path">The storage path.</param>
    /// <param name="sha256">The hash of the content.</param>
    public void AttachXml(string path, string sha256)
    {
        XmlStoragePath = path;
        Sha256Hash = sha256;
    }

    /// <summary>
    /// Records the outcome of a transmission or of the reception of the file, whatever the previous status.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <param name="validationErrors">The errors as a JSON array.</param>
    public void Record(string status, string? validationErrors)
    {
        Status = status;
        ValidationErrors = validationErrors;
    }

    /// <summary>
    /// Records the identifier SDI assigned to the transmission.
    /// </summary>
    /// <param name="sdiIdentifier">The identifier.</param>
    /// <param name="at">The instant of the transmission.</param>
    public void MarkTransmitted(string sdiIdentifier, DateTime at)
    {
        SdiIdentifier = sdiIdentifier;
        TransmittedAt = at;
    }

    /// <summary>
    /// Moves the envelope to another status when the lifecycle allows it.
    /// </summary>
    /// <param name="status">The requested status.</param>
    /// <returns><see langword="true"/> when the envelope is now in the requested status.</returns>
    public bool TryTransition(string status)
    {
        if (string.Equals(Status, status, StringComparison.Ordinal))
        {
            return true;
        }

        if (!FpaStatuses.CanTransition(Status, status))
        {
            return false;
        }

        Status = status;
        return true;
    }

    /// <summary>
    /// Records the rejection of SDI and opens the resubmission window. Does nothing when the lifecycle forbids it.
    /// </summary>
    /// <param name="at">The instant of the rejection.</param>
    /// <param name="deadline">The end of the resubmission window.</param>
    /// <param name="errors">The rejection errors as a JSON array.</param>
    public void Reject(DateTime at, DateTime deadline, string errors)
    {
        if (!string.Equals(Status, FpaStatuses.Rejected, StringComparison.Ordinal) && TryTransition(FpaStatuses.Rejected))
        {
            RejectedAt = at;
            ResubmissionDeadlineAt = deadline;
            ValidationErrors = errors;
        }
    }
}
