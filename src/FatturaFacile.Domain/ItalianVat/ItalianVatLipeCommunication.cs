// <copyright file="ItalianVatLipeCommunication.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// The quarterly LIPE communication (D.L. 193/2016): the generated file, its checks, its reconciliation with the ledger and
/// the signature and transmission status.
/// </summary>
/// <param name="year">The tax year.</param>
/// <param name="quarter">The quarter, from 1 to 4.</param>
public sealed class ItalianVatLipeCommunication(int year, int quarter) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest file name.</summary>
    public const int FileNameMaxLength = 80;

    /// <summary>The longest status.</summary>
    public const int StatusMaxLength = 20;

    /// <summary>The length of a SHA-256 digest in hexadecimal.</summary>
    public const int DigestLength = 64;

    /// <summary>The longest signer fingerprint.</summary>
    public const int FingerprintMaxLength = 80;

    /// <summary>The longest transmission protocol.</summary>
    public const int ProtocolMaxLength = 40;

    /// <summary>The longest rejection reason.</summary>
    public const int ReasonMaxLength = 1000;

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the tax year.</summary>
    public int Year { get; } = year;

    /// <summary>Gets the quarter.</summary>
    public int Quarter { get; } = quarter;

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; } = ItalianVatLipeStatuses.Draft;

    /// <summary>Gets the settlements of the quarter, as a JSON array.</summary>
    public string SettlementIdsJson { get; private set; } = "[]";

    /// <summary>Gets the totals, as a JSON object.</summary>
    public string TotalsJson { get; private set; } = "{}";

    /// <summary>Gets the file name.</summary>
    public string? FileName { get; private set; }

    /// <summary>Gets the content of the XML file.</summary>
    public string? XmlContent { get; private set; }

    /// <summary>Gets the schema and identifier errors, as a JSON array.</summary>
    public string XsdErrorsJson { get; private set; } = "[]";

    /// <summary>Gets the reconciliation status.</summary>
    public string ReconciliationStatus { get; private set; } = ItalianVatLipeStatuses.Unbalanced;

    /// <summary>Gets the reconciliation diagnostics, as a JSON object.</summary>
    public string? ReconciliationJson { get; private set; }

    /// <summary>Gets the signature status.</summary>
    public string SignatureStatus { get; private set; } = ItalianVatLipeStatuses.NotSigned;

    /// <summary>Gets the SHA-256 digest of the signed file.</summary>
    public string? SignatureDigest { get; private set; }

    /// <summary>Gets the fingerprint of the signer certificate.</summary>
    public string? SignerFingerprint { get; private set; }

    /// <summary>Gets when the signature was attached (UTC).</summary>
    public DateTime? SignedAt { get; private set; }

    /// <summary>Gets the protocol of the transmission receipt.</summary>
    public string? TransmissionProtocol { get; private set; }

    /// <summary>Gets when the file was transmitted (UTC).</summary>
    public DateTime? TransmittedAt { get; private set; }

    /// <summary>Gets why the file was rejected.</summary>
    public string? RejectionReason { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Stores a new file; the signature and the transmission of the previous one are discarded.</summary>
    /// <param name="content">The generated content.</param>
    /// <exception cref="InvalidOperationException">The communication was transmitted.</exception>
    public void Rebuild(ItalianVatLipeContent content)
    {
        ArgumentNullException.ThrowIfNull(content);
        if (string.Equals(Status, ItalianVatLipeStatuses.Transmitted, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("A transmitted communication is never replaced.");
        }

        Status = content.Status;
        SettlementIdsJson = content.SettlementIdsJson;
        TotalsJson = content.TotalsJson;
        FileName = content.FileName;
        XmlContent = content.XmlContent;
        XsdErrorsJson = content.XsdErrorsJson;
        ClearSignature(ItalianVatLipeStatuses.NotSigned);
        TransmissionProtocol = null;
        TransmittedAt = null;
        RejectionReason = null;
    }

    /// <summary>Records the outcome of a reconciliation.</summary>
    /// <param name="status">Balanced or unbalanced.</param>
    /// <param name="json">The diagnostics.</param>
    public void Reconcile(string status, string json)
    {
        ReconciliationStatus = status;
        ReconciliationJson = json;
    }

    /// <summary>Records a verified signature of the current file.</summary>
    /// <param name="digest">The digest of the signed content.</param>
    /// <param name="fingerprint">The certificate fingerprint.</param>
    /// <param name="at">The instant (UTC).</param>
    public void Sign(string digest, string? fingerprint, DateTime at)
    {
        Status = ItalianVatLipeStatuses.FileSigned;
        SignatureStatus = ItalianVatLipeStatuses.FileSigned;
        SignatureDigest = digest;
        SignerFingerprint = fingerprint;
        SignedAt = at;
    }

    /// <summary>Records a signature that did not verify: the file goes back to validated.</summary>
    public void RejectSignature()
    {
        ClearSignature(ItalianVatLipeStatuses.SignatureInvalid);
        Status = ItalianVatLipeStatuses.Validated;
    }

    /// <summary>Declares the file ready for transmission.</summary>
    public void MarkReady() => Status = ItalianVatLipeStatuses.Ready;

    /// <summary>Records the receipt of the transmission.</summary>
    /// <param name="protocol">The protocol number.</param>
    /// <param name="at">The instant of the transmission (UTC).</param>
    public void MarkTransmitted(string protocol, DateTime at)
    {
        Status = ItalianVatLipeStatuses.Transmitted;
        TransmissionProtocol = protocol;
        TransmittedAt = at;
        RejectionReason = null;
    }

    /// <summary>Records the rejection of the file.</summary>
    /// <param name="reason">The reason.</param>
    public void MarkRejected(string reason)
    {
        Status = ItalianVatLipeStatuses.Rejected;
        RejectionReason = reason;
    }

    private void ClearSignature(string status)
    {
        SignatureStatus = status;
        SignatureDigest = null;
        SignerFingerprint = null;
        SignedAt = null;
    }
}
