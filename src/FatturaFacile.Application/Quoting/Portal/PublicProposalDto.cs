// <copyright file="PublicProposalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// The proposal as the customer sees it: no cost, no margin, only the lines the choices of the customer keep in the offer.
/// </summary>
/// <param name="QuoteNumber">The quote number.</param>
/// <param name="Status">The status of the quote.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Locale">The language of the proposal.</param>
/// <param name="CustomerName">The customer.</param>
/// <param name="ValidUntil">The last day the proposal is valid (yyyy-MM-dd).</param>
/// <param name="PaymentTerms">The payment terms.</param>
/// <param name="Incoterms">The Incoterms.</param>
/// <param name="CoverLetter">The cover letter.</param>
/// <param name="TermsAndConditions">The terms and conditions.</param>
/// <param name="SignatureLevel">The signature level the proposal needs.</param>
/// <param name="Sections">The sections with their subtotal.</param>
/// <param name="Lines">The lines with the choice of the customer.</param>
/// <param name="TaxBreakdown">The tax by rate.</param>
/// <param name="Totals">The totals of the chosen lines.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The DTO mirrors the fields of the public proposal.")]
public sealed record PublicProposalDto(
    string QuoteNumber,
    string Status,
    string Currency,
    string Locale,
    string? CustomerName,
    string? ValidUntil,
    string? PaymentTerms,
    string? Incoterms,
    string? CoverLetter,
    string? TermsAndConditions,
    string SignatureLevel,
    IReadOnlyList<PublicProposalSectionDto> Sections,
    IReadOnlyList<PublicProposalLineDto> Lines,
    IReadOnlyList<PublicProposalTaxDto> TaxBreakdown,
    PublicProposalTotalsDto Totals)
{
    /// <summary>Gets a value indicating whether the signed proposal can be downloaded.</summary>
    public bool HasSignedDocument { get; init; }

    /// <summary>Gets the questions and answers on the proposal.</summary>
    public IReadOnlyList<PublicProposalCommentDto> Comments { get; init; } = [];
}
