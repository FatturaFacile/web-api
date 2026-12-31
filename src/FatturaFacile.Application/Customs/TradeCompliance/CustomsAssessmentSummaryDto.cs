// <copyright file="CustomsAssessmentSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.TradeCompliance;

/// <summary>An archived assessment decision of a declaration.</summary>
/// <param name="Id">The decision.</param>
/// <param name="DeclarationId">The declaration.</param>
/// <param name="DocumentType">The type of the document, the export decision being the proof of export.</param>
/// <param name="Version">The version of the decision.</param>
public sealed record CustomsAssessmentSummaryDto(Guid Id, Guid DeclarationId, string DocumentType, int Version)
{
    /// <summary>Gets the movement reference number.</summary>
    public string Mrn { get; init; } = string.Empty;

    /// <summary>Gets the duty assessed.</summary>
    public decimal DutyAmount { get; init; }

    /// <summary>Gets the VAT assessed.</summary>
    public decimal VatAmount { get; init; }

    /// <summary>Gets a value indicating whether the amount is not collected.</summary>
    public bool AmountNotCharged { get; init; }
}
