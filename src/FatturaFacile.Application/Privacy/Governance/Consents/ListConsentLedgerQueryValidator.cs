// <copyright file="ListConsentLedgerQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Privacy.Governance.Consents;

/// <summary>
/// Validates <see cref="ListConsentLedgerQuery"/> with the inline rules of Laravel "ConsentLedgerController::index".
/// </summary>
public sealed class ListConsentLedgerQueryValidator : AbstractValidator<ListConsentLedgerQuery>
{
    /// <summary>
    /// The values of a boolean query parameter.
    /// </summary>
    public static readonly IReadOnlyList<string> BooleanValues = ["true", "false", "1", "0"];

    /// <summary>
    /// Initializes a new instance of the <see cref="ListConsentLedgerQueryValidator"/> class.
    /// </summary>
    public ListConsentLedgerQueryValidator()
    {
        _ = RuleFor(q => q.SubjectIdentifier)
            .MaximumLength(255)
            .WithMessage("The subject identifier field must not be greater than 255 characters.")
            .OverridePropertyName("subject_identifier");
        _ = RuleFor(q => q.SubjectEntityId)
            .MaximumLength(64)
            .WithMessage("The subject entity id field must not be greater than 64 characters.")
            .OverridePropertyName("subject_entity_id");
        _ = RuleFor(q => q.PurposeCode)
            .MaximumLength(60)
            .WithMessage("The purpose code field must not be greater than 60 characters.")
            .OverridePropertyName("purpose_code");
        _ = RuleFor(q => q.PolicyVersion)
            .MaximumLength(40)
            .WithMessage("The policy version field must not be greater than 40 characters.")
            .OverridePropertyName("policy_version");
        _ = RuleFor(q => q.ConsentGranted)
            .Must(value => BooleanValues.Contains(value, StringComparer.OrdinalIgnoreCase))
            .WithMessage("The consent granted field must be true or false.")
            .OverridePropertyName("consent_granted")
            .When(q => !string.IsNullOrWhiteSpace(q.ConsentGranted));
    }
}
