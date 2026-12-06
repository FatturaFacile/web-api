// <copyright file="ReportPrivacyBreachCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;
using FluentValidation;

namespace FatturaFacile.Application.Privacy.Compliance.Breaches;

/// <summary>
/// Validates <see cref="ReportPrivacyBreachCommand"/> with the inline rules of Laravel "PrivacyComplianceController::storeBreach".
/// </summary>
public sealed class ReportPrivacyBreachCommandValidator : AbstractValidator<ReportPrivacyBreachCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReportPrivacyBreachCommandValidator"/> class.
    /// </summary>
    public ReportPrivacyBreachCommandValidator()
    {
        _ = RuleFor(c => c.Title).RequiredText("title", PrivacyDataBreach.TitleMaxLength);
        _ = RuleFor(c => c.Severity).RequiredOneOf("severity", PrivacyBreachSeverities.All);
        _ = RuleFor(c => c.AffectedRecordsCount).AtLeast("affected_records_count", 0);
        _ = RuleFor(c => c.AffectedSubjectsCount).AtLeast("affected_subjects_count", 0);
        _ = RuleFor(c => c.Description).OptionalText("description", PrivacyDataBreach.DescriptionMaxLength);
        _ = RuleFor(c => c.DataCategories).RequiredTextList("data_categories", PrivacyDataBreach.CategoryMaxLength);
        _ = RuleFor(c => c.LikelyConsequences).OptionalText("likely_consequences", PrivacyDataBreach.NoteMaxLength);
        _ = RuleFor(c => c.MitigationMeasures).OptionalText("mitigation_measures", PrivacyDataBreach.NoteMaxLength);
    }
}
