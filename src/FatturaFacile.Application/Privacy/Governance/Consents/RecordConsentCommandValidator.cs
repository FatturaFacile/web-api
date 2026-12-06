// <copyright file="RecordConsentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Privacy;
using FluentValidation;

namespace FatturaFacile.Application.Privacy.Governance.Consents;

/// <summary>
/// Validates <see cref="RecordConsentCommand"/> with the rules of Laravel "RecordConsentRequest".
/// </summary>
public sealed class RecordConsentCommandValidator : AbstractValidator<RecordConsentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecordConsentCommandValidator"/> class.
    /// </summary>
    public RecordConsentCommandValidator()
    {
        _ = RuleFor(c => c.SubjectType)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The subject type field is required.")
            .Must(DsarSubjectTypes.IsValid)
            .WithMessage("The selected subject type is invalid.")
            .OverridePropertyName("subject_type");
        _ = RuleFor(c => c.SubjectEntityId)
            .MaximumLength(64)
            .WithMessage("The subject entity id field must not be greater than 64 characters.")
            .OverridePropertyName("subject_entity_id");
        _ = RuleFor(c => c.SubjectIdentifier)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The subject identifier field is required.")
            .MaximumLength(255)
            .WithMessage("The subject identifier field must not be greater than 255 characters.")
            .OverridePropertyName("subject_identifier");
        _ = RuleFor(c => c.PurposeCode)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The purpose code field is required.")
            .MaximumLength(60)
            .WithMessage("The purpose code field must not be greater than 60 characters.")
            .Matches("^[A-Z0-9_]+$")
            .WithMessage("The purpose code field format is invalid.")
            .OverridePropertyName("purpose_code");
        _ = RuleFor(c => c.ConsentGranted)
            .NotNull()
            .WithMessage("The consent granted field is required.")
            .OverridePropertyName("consent_granted");
        _ = RuleFor(c => c.PolicyVersion)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The policy version field is required.")
            .MaximumLength(40)
            .WithMessage("The policy version field must not be greater than 40 characters.")
            .OverridePropertyName("policy_version");
        _ = RuleFor(c => c.ProofChannel)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The proof channel field is required.")
            .Must(ConsentProofChannels.IsValid)
            .WithMessage("The selected proof channel is invalid.")
            .OverridePropertyName("proof_channel");
        _ = RuleFor(c => c.IpAddress)
            .Must(value => IPAddress.TryParse(value, out _))
            .WithMessage("The ip address field must be a valid IP address.")
            .OverridePropertyName("ip_address")
            .When(c => !string.IsNullOrWhiteSpace(c.IpAddress));
        _ = RuleFor(c => c.UserAgent)
            .MaximumLength(500)
            .WithMessage("The user agent field must not be greater than 500 characters.")
            .OverridePropertyName("user_agent");
    }
}
