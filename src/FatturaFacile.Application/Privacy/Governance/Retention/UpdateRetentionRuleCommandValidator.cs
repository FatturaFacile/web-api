// <copyright file="UpdateRetentionRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;
using FluentValidation;

namespace FatturaFacile.Application.Privacy.Governance.Retention;

/// <summary>
/// Validates <see cref="UpdateRetentionRuleCommand"/> with the rules of Laravel "UpdateRetentionRuleRequest".
/// </summary>
public sealed class UpdateRetentionRuleCommandValidator : AbstractValidator<UpdateRetentionRuleCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateRetentionRuleCommandValidator"/> class.
    /// </summary>
    public UpdateRetentionRuleCommandValidator()
    {
        _ = RuleFor(c => c.RetentionDays.Value)
            .InclusiveBetween(1, DataRetentionRule.MaxRetentionDays)
            .WithMessage("The retention days field must be between 1 and 36500.")
            .OverridePropertyName("retention_days")
            .When(c => c.RetentionDays.Value is not null);
        _ = RuleFor(c => c.ActionOnExpiry.Value)
            .Must(RetentionExpiryActions.IsValid)
            .WithMessage("The selected action on expiry is invalid.")
            .OverridePropertyName("action_on_expiry")
            .When(c => c.ActionOnExpiry.Value is not null);
        _ = RuleFor(c => c.LegalBasisNote.Value)
            .MaximumLength(DataRetentionRule.NoteMaxLength)
            .WithMessage("The legal basis note field must not be greater than 500 characters.")
            .OverridePropertyName("legal_basis_note")
            .When(c => c.LegalBasisNote.Value is not null);
    }
}
