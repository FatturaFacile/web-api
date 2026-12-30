// <copyright file="LegalActAnalysis.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CertifiedMail;

/// <summary>
/// Reading of a certified message.
/// </summary>
/// <param name="Language">Detected language.</param>
/// <param name="Jurisdiction">IT or CH.</param>
/// <param name="Category">Kind of act.</param>
/// <param name="Confidence">Confidence from 0 to 1.</param>
/// <param name="Authority">Issuing authority.</param>
/// <param name="TaxIds">Fiscal identifiers found.</param>
/// <param name="Ibans">IBANs found.</param>
/// <param name="CaseReference">Case or protocol number.</param>
/// <param name="Amount">Largest amount.</param>
/// <param name="Currency">Currency of the amount.</param>
/// <param name="Summary">First sentences.</param>
/// <param name="Clauses">Terms of the act.</param>
/// <param name="MatchedTerms">Words that decided the category.</param>
public sealed record LegalActAnalysis(
    string Language,
    string Jurisdiction,
    string Category,
    decimal Confidence,
    string? Authority,
    IReadOnlyList<string> TaxIds,
    IReadOnlyList<string> Ibans,
    string? CaseReference,
    decimal? Amount,
    string? Currency,
    string Summary,
    IReadOnlyList<DeadlineClause> Clauses,
    IReadOnlyList<string> MatchedTerms);
