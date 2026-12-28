// <copyright file="CustomsExportProofDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.TradeCompliance;

/// <summary>The proof of export of a declaration.</summary>
/// <param name="HasProof">Whether an export assessment decision is archived.</param>
/// <param name="Decision">The latest one.</param>
public sealed record CustomsExportProofDto(bool HasProof, CustomsAssessmentSummaryDto? Decision);
