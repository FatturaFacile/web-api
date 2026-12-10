// <copyright file="CpqQuoteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Quoting.Quotes;

/// <summary>
/// A revision of an interactive quote (Laravel "CpqQuoteResource"). The sections, lines, audit events, signature envelopes and
/// comments are present only when the revision was loaded with them.
/// </summary>
/// <param name="Id">The revision.</param>
/// <param name="RootQuoteId">The first revision of the quote.</param>
/// <param name="ParentQuoteId">The revision it was cloned from.</param>
/// <param name="QuoteNumber">The quote number.</param>
/// <param name="Revision">The revision number.</param>
/// <param name="Status">The status.</param>
/// <param name="Jurisdiction">The jurisdiction.</param>
/// <param name="Locale">The locale.</param>
/// <param name="ContactId">The customer record.</param>
/// <param name="CustomerName">The customer name.</param>
/// <param name="CustomerEmail">The customer e-mail address.</param>
/// <param name="Currency">The currency.</param>
/// <param name="ValidUntil">The last day of validity ("yyyy-MM-dd").</param>
/// <param name="PaymentTerms">The payment terms.</param>
/// <param name="Incoterms">The incoterms.</param>
/// <param name="CoverLetter">The cover letter.</param>
/// <param name="TermsAndConditions">The terms and conditions.</param>
/// <param name="HeaderDiscountPercent">The discount of the whole quote, with four decimals.</param>
/// <param name="MinMarginPercent">The minimum margin, with four decimals.</param>
/// <param name="RequiresApproval">Whether the margin is below the minimum.</param>
/// <param name="AutoConvert">Whether the accepted proposal converts automatically.</param>
/// <param name="AutoConvertTarget">The automatic conversion target.</param>
/// <param name="SignatureLevel">The signature level.</param>
/// <param name="Totals">The totals.</param>
/// <param name="SnapshotHash">The hash of the frozen snapshot.</param>
/// <param name="IssuedAt">The time the revision was sent.</param>
/// <param name="AcceptedAt">The time the customer accepted.</param>
/// <param name="SignedDocumentHash">The hash of the signed proposal.</param>
/// <param name="AuditCertificateHash">The hash of the audit certificate.</param>
/// <param name="ConvertedSalesOrderId">The sales order the quote was converted into.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The DTO mirrors the fields of the Laravel resource.")]
public sealed record CpqQuoteDto(
    Guid Id,
    Guid? RootQuoteId,
    Guid? ParentQuoteId,
    string QuoteNumber,
    int Revision,
    string Status,
    string Jurisdiction,
    string Locale,
    Guid? ContactId,
    string? CustomerName,
    string? CustomerEmail,
    string Currency,
    string? ValidUntil,
    string? PaymentTerms,
    string? Incoterms,
    string? CoverLetter,
    string? TermsAndConditions,
    string HeaderDiscountPercent,
    string? MinMarginPercent,
    bool RequiresApproval,
    bool AutoConvert,
    string? AutoConvertTarget,
    string SignatureLevel,
    CpqQuoteTotalsDto Totals,
    string? SnapshotHash,
    DateTime? IssuedAt,
    DateTime? AcceptedAt,
    string? SignedDocumentHash,
    string? AuditCertificateHash,
    Guid? ConvertedSalesOrderId)
{
    /// <summary>Gets the sections, when loaded.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<CpqSectionDto>? Sections { get; init; }

    /// <summary>Gets the lines, when loaded.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<CpqLineDto>? Lines { get; init; }

    /// <summary>Gets the audit events, when loaded.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<CpqAuditEventDto>? AuditEvents { get; init; }

    /// <summary>Gets the signature envelopes, when loaded.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<CpqSignatureEnvelopeDto>? SignatureEnvelopes { get; init; }

    /// <summary>Gets the comments, when loaded.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<CpqCommentDto>? Comments { get; init; }
}
