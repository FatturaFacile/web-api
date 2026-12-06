// <copyright file="CreatePrivacyProcessingActivityCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;
using FluentValidation;

namespace FatturaFacile.Application.Privacy.Compliance.Activities;

/// <summary>
/// Validates <see cref="CreatePrivacyProcessingActivityCommand"/> with the inline rules of Laravel "PrivacyComplianceController::storeProcessingActivity".
/// </summary>
public sealed class CreatePrivacyProcessingActivityCommandValidator : AbstractValidator<CreatePrivacyProcessingActivityCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreatePrivacyProcessingActivityCommandValidator"/> class.
    /// </summary>
    public CreatePrivacyProcessingActivityCommandValidator()
    {
        _ = RuleFor(c => c.Title).RequiredText("title", PrivacyProcessingActivity.TitleMaxLength);
        _ = RuleFor(c => c.Purpose).RequiredText("purpose", PrivacyProcessingActivity.TextMaxLength);
        _ = RuleFor(c => c.LegalBasis).RequiredText("legal_basis", PrivacyProcessingActivity.LegalBasisMaxLength);
        _ = RuleFor(c => c.DataCategories).RequiredTextList("data_categories", PrivacyProcessingActivity.ShortMaxLength);
        _ = RuleFor(c => c.SubjectCategories).RequiredTextList("subject_categories", PrivacyProcessingActivity.ShortMaxLength);
        _ = RuleFor(c => c.TransferSafeguards).OptionalText("transfer_safeguards", PrivacyProcessingActivity.ShortMaxLength);
        _ = RuleFor(c => c.RetentionPeriod).RequiredText("retention_period", PrivacyProcessingActivity.RetentionMaxLength);
        _ = RuleFor(c => c.SecurityMeasures).OptionalText("security_measures", PrivacyProcessingActivity.TextMaxLength);
        _ = RuleFor(c => c.Status).OptionalOneOf("status", [PrivacyProcessingActivity.StatusActive, PrivacyProcessingActivity.StatusArchived]);
    }
}
