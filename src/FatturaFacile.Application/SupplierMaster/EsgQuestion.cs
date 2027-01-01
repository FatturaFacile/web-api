// <copyright file="EsgQuestion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>A question of the built-in qualification questionnaire.</summary>
/// <param name="Id">The stable identifier.</param>
/// <param name="Code">The code.</param>
/// <param name="Pillar">E, S, G or C.</param>
/// <param name="QuestionType">boolean, single_choice, multiple_choice, numeric or file.</param>
/// <param name="Weight">The weight inside the pillar.</param>
/// <param name="IsRequired">Whether it must be answered.</param>
/// <param name="RequiresEvidence">Whether it needs an evidence file.</param>
/// <param name="Options">The choices, or <see langword="null"/>.</param>
/// <param name="NumericRules">The numeric range, or <see langword="null"/>.</param>
public sealed record EsgQuestion(
    Guid Id,
    string Code,
    string Pillar,
    string QuestionType,
    decimal Weight,
    bool IsRequired,
    bool RequiresEvidence,
    IReadOnlyList<EsgOption>? Options,
    EsgNumericRules? NumericRules)
{
    /// <summary>Gets the translation key of the question.</summary>
    public string LabelKey => "supplier_master.esg.question." + Code;
}
