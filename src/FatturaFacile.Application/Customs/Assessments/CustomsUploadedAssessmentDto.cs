// <copyright file="CustomsUploadedAssessmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>An uploaded decision and whether it was new.</summary>
/// <param name="Decision">The decision.</param>
/// <param name="IsNew">Whether it was not in the archive yet.</param>
public sealed record CustomsUploadedAssessmentDto(CustomsAssessmentDecisionDto Decision, bool IsNew);
