// <copyright file="QuoteSignatureSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Signing;

/// <summary>
/// The outcome of a signature: the quote and the SHA-256 of the signed documents.
/// </summary>
/// <param name="QuoteNumber">The quote number.</param>
/// <param name="Status">The status of the quote.</param>
/// <param name="SignedDocumentHash">The SHA-256 of the signed proposal.</param>
/// <param name="AuditCertificateHash">The SHA-256 of the audit certificate.</param>
public sealed record QuoteSignatureSummaryDto(string QuoteNumber, string Status, string? SignedDocumentHash, string? AuditCertificateHash);
