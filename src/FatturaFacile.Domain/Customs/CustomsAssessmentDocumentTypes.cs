// <copyright file="CustomsAssessmentDocumentTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Customs;

/// <summary>The document types of the assessment decisions (edecReceipt schema v3.0).</summary>
public static class CustomsAssessmentDocumentTypes
{
    /// <summary>Customs duties.</summary>
    public const string CustomsDuties = "taxationDecisionCustomsDuties";

    /// <summary>Import VAT.</summary>
    public const string Vat = "taxationDecisionVAT";

    /// <summary>Export, the proof of export.</summary>
    public const string Export = "taxationDecisionExport";

    /// <summary>Refund of customs duties.</summary>
    public const string RefundCustomsDuties = "refundCustomsDuties";

    /// <summary>Refund of import VAT.</summary>
    public const string RefundVat = "refundVAT";

    /// <summary>Gets every document type.</summary>
    public static IReadOnlyList<string> All { get; } = [CustomsDuties, Vat, Export, RefundCustomsDuties, RefundVat];

    /// <summary>Gets the direction of a document type.</summary>
    /// <param name="documentType">The document type.</param>
    /// <returns>"export" for the export decision, "import" for the others.</returns>
    public static string DirectionOf(string documentType) =>
        string.Equals(documentType, Export, StringComparison.Ordinal) ? CustomsDeclarationTypes.Export : CustomsDeclarationTypes.Import;

    /// <summary>Determines whether a document type concerns VAT.</summary>
    /// <param name="documentType">The document type.</param>
    /// <returns><see langword="true"/> for the VAT decision and the VAT refund.</returns>
    public static bool IsVat(string documentType) =>
        string.Equals(documentType, Vat, StringComparison.Ordinal) || string.Equals(documentType, RefundVat, StringComparison.Ordinal);

    /// <summary>Determines whether a document type gives money back.</summary>
    /// <param name="documentType">The document type.</param>
    /// <returns><see langword="true"/> for the refunds.</returns>
    public static bool IsRefund(string documentType) =>
        string.Equals(documentType, RefundCustomsDuties, StringComparison.Ordinal) || string.Equals(documentType, RefundVat, StringComparison.Ordinal);
}
