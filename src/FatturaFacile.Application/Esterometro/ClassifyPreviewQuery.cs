// <copyright file="ClassifyPreviewQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Previews the classification of a supplier invoice, or of fiscal attributes, without storing anything.</summary>
/// <param name="PassiveInvoiceId">The supplier invoice; the fiscal attributes are read from it.</param>
/// <param name="SupplierCountryCode">The country of the supplier, when there is no supplier invoice.</param>
/// <param name="TransactionNature">The nature of the transaction.</param>
/// <param name="SourceVatNature">The VAT nature of the supplier invoice.</param>
/// <param name="HasCustomsImportBill">Whether a customs bill covers the import.</param>
/// <param name="SupplierChargedItalianVat">Whether the San Marino supplier charged Italian VAT.</param>
/// <param name="RegularizationTrigger">What triggers a regularization.</param>
/// <param name="OverrideDocumentType">The type chosen by the user.</param>
public sealed record ClassifyPreviewQuery(
    Guid? PassiveInvoiceId,
    string? SupplierCountryCode,
    string? TransactionNature,
    string? SourceVatNature,
    bool HasCustomsImportBill,
    bool SupplierChargedItalianVat,
    string? RegularizationTrigger,
    string? OverrideDocumentType)
    : IQuery<ClassificationResultDto>;
