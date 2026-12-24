// <copyright file="CustomsAssessmentSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.TradeCompliance;

/// <summary>An archived assessment decision of a declaration.</summary>
/// <param name="Id">The decision.</param>
/// <param name="DeclarationId">The declaration.</param>
/// <param name="DocumentType">The type of the document, "export" for the proof of export.</param>
/// <param name="Version">The version of the decision.</param>
public sealed record CustomsAssessmentSummaryDto(Guid Id, Guid DeclarationId, string DocumentType, int Version);
