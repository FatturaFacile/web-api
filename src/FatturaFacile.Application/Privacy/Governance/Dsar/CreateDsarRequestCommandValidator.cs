// <copyright file="CreateDsarRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;
using FluentValidation;

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// Validates <see cref="CreateDsarRequestCommand"/> with the rules of Laravel "CreateDsarRequest".
/// </summary>
public sealed class CreateDsarRequestCommandValidator : AbstractValidator<CreateDsarRequestCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateDsarRequestCommandValidator"/> class.
    /// </summary>
    public CreateDsarRequestCommandValidator()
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
        _ = RuleFor(c => c.SubjectEmail)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The subject email field is required.")
            .EmailAddress()
            .WithMessage("The subject email field must be a valid email address.")
            .MaximumLength(255)
            .WithMessage("The subject email field must not be greater than 255 characters.")
            .OverridePropertyName("subject_email");
        _ = RuleFor(c => c.SubjectFullName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The subject full name field is required.")
            .MaximumLength(255)
            .WithMessage("The subject full name field must not be greater than 255 characters.")
            .OverridePropertyName("subject_full_name");
        _ = RuleFor(c => c.RequestType)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The request type field is required.")
            .Must(DsarRequestTypes.IsValid)
            .WithMessage("The selected request type is invalid.")
            .OverridePropertyName("request_type");
        _ = RuleFor(c => c.AuditNotes)
            .MaximumLength(5000)
            .WithMessage("The audit notes field must not be greater than 5000 characters.")
            .OverridePropertyName("audit_notes");
    }
}
