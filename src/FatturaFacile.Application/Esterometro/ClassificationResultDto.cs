// <copyright file="ClassificationResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Esterometro;

/// <summary>The outcome of the classification of a supplier invoice.</summary>
/// <param name="RequiresSelfInvoice">Whether a self-invoice is due.</param>
/// <param name="SuggestedDocumentType">The type the rules suggest.</param>
/// <param name="DocumentType">The type that applies: the override, or the suggestion.</param>
/// <param name="IsTypeOverridden">Whether the override differs from the suggestion.</param>
/// <param name="SupplierCountryCode">The country of the supplier.</param>
/// <param name="SupplierRegion">The region of the supplier.</param>
/// <param name="TransactionNature">The nature of the transaction.</param>
/// <param name="SourceVatNature">The VAT nature of the supplier invoice.</param>
/// <param name="DefaultVatRate">The VAT rate of the lines.</param>
/// <param name="DefaultVatNature">The VAT nature of a line without VAT.</param>
/// <param name="DefaultDeductibilityPercent">The percentage of the VAT that can be deducted.</param>
/// <param name="SoggettoEmittente">The issuer of the document.</param>
/// <param name="MatchedRuleCode">The rule that matched.</param>
/// <param name="LegalReference">The legal reference.</param>
/// <param name="ComplianceWarnings">The warnings.</param>
public sealed record ClassificationResultDto(
    bool RequiresSelfInvoice,
    string? SuggestedDocumentType,
    string? DocumentType,
    bool IsTypeOverridden,
    string SupplierCountryCode,
    string SupplierRegion,
    string TransactionNature,
    string? SourceVatNature,
    decimal DefaultVatRate,
    string? DefaultVatNature,
    decimal DefaultDeductibilityPercent,
    string SoggettoEmittente,
    string? MatchedRuleCode,
    string? LegalReference,
    IReadOnlyList<ComplianceWarningDto> ComplianceWarnings);
