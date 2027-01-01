// <copyright file="OnboardingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>A qualification of a supplier with its questionnaire.</summary>
/// <param name="Id">The onboarding.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Status">draft, in_progress, submitted, approved or rejected.</param>
/// <param name="Questionnaire">The questionnaire.</param>
/// <param name="Checklist">The checklist.</param>
/// <param name="PillarScores">The pillar scores.</param>
/// <param name="OverallScore">The overall score.</param>
/// <param name="SubmittedAt">When it was submitted.</param>
/// <param name="DecidedAt">When it was decided.</param>
/// <param name="DecisionNotes">The notes of the decision.</param>
/// <param name="Signoff">The sign-off record.</param>
/// <param name="Questions">The questions with their answers.</param>
public sealed record OnboardingDto(
    Guid Id,
    Guid SupplierId,
    string Status,
    QuestionnaireDto Questionnaire,
    JsonElement? Checklist,
    JsonElement? PillarScores,
    decimal? OverallScore,
    DateTime? SubmittedAt,
    DateTime? DecidedAt,
    string? DecisionNotes,
    JsonElement? Signoff,
    IReadOnlyList<OnboardingQuestionDto> Questions);
