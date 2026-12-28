// <copyright file="OnboardingQuestionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>A question with its answer.</summary>
/// <param name="Id">The question.</param>
/// <param name="Code">The code.</param>
/// <param name="Pillar">The pillar.</param>
/// <param name="QuestionType">The type.</param>
/// <param name="Weight">The weight.</param>
/// <param name="IsRequired">Whether it is required.</param>
/// <param name="RequiresEvidence">Whether it needs evidence.</param>
/// <param name="Options">The choices.</param>
/// <param name="NumericRules">The numeric range.</param>
/// <param name="LabelKey">The label key.</param>
/// <param name="Answer">The answer.</param>
public sealed record OnboardingQuestionDto(
    Guid Id,
    string Code,
    string Pillar,
    string QuestionType,
    decimal Weight,
    bool IsRequired,
    bool RequiresEvidence,
    IReadOnlyList<EsgOption>? Options,
    EsgNumericRules? NumericRules,
    string LabelKey,
    OnboardingAnswerDto? Answer);
