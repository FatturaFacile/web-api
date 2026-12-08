// <copyright file="ItalianVatLipeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// A LIPE communication.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Year">The year.</param>
/// <param name="Quarter">The quarter.</param>
/// <param name="Status">The status.</param>
/// <param name="SettlementIds">The settlements of the quarter.</param>
/// <param name="Totals">The totals.</param>
/// <param name="FileName">The file name.</param>
/// <param name="XsdErrors">The schema and identifier errors.</param>
/// <param name="ReconciliationStatus">The reconciliation status.</param>
/// <param name="Reconciliation">The reconciliation diagnostics.</param>
/// <param name="SignatureStatus">The signature status.</param>
/// <param name="SignatureDigest">The digest of the signed file.</param>
/// <param name="SignerFingerprint">The signer certificate fingerprint.</param>
/// <param name="SignedAt">When it was signed.</param>
/// <param name="TransmissionProtocol">The transmission protocol.</param>
/// <param name="TransmittedAt">When it was transmitted.</param>
/// <param name="RejectionReason">Why it was rejected.</param>
public sealed record ItalianVatLipeDto(
    Guid Id,
    int Year,
    int Quarter,
    string Status,
    IReadOnlyList<Guid> SettlementIds,
    ItalianVatLipeTotals Totals,
    string? FileName,
    IReadOnlyList<string> XsdErrors,
    string ReconciliationStatus,
    ItalianVatLipeReconciliation? Reconciliation,
    string SignatureStatus,
    string? SignatureDigest,
    string? SignerFingerprint,
    string? SignedAt,
    string? TransmissionProtocol,
    string? TransmittedAt,
    string? RejectionReason);
