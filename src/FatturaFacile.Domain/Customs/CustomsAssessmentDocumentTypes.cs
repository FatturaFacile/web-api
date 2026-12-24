// <copyright file="CustomsAssessmentDocumentTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Customs;

/// <summary>The document types of the assessment decisions (edecReceipt schema v3.0) that concern an import.</summary>
public static class CustomsAssessmentDocumentTypes
{
    /// <summary>Customs duties.</summary>
    public const string CustomsDuties = "taxationDecisionCustomsDuties";

    /// <summary>Import VAT.</summary>
    public const string Vat = "taxationDecisionVAT";

    /// <summary>Refund of customs duties.</summary>
    public const string RefundCustomsDuties = "refundCustomsDuties";

    /// <summary>Refund of import VAT.</summary>
    public const string RefundVat = "refundVAT";
}
