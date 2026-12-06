// <copyright file="RegisterPrivacyRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;
using FluentValidation;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Validates <see cref="RegisterPrivacyRequestCommand"/> with the inline rules of Laravel "PrivacyComplianceController::storeDataSubjectRequest".
/// </summary>
public sealed class RegisterPrivacyRequestCommandValidator : AbstractValidator<RegisterPrivacyRequestCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RegisterPrivacyRequestCommandValidator"/> class.
    /// </summary>
    public RegisterPrivacyRequestCommandValidator()
    {
        _ = RuleFor(c => c.RequestType).RequiredOneOf("request_type", PrivacyRequestTypes.All);
        _ = RuleFor(c => c.Regulation).OptionalOneOf("regulation", PrivacyRegulations.Request);
        _ = RuleFor(c => c.SubjectType).RequiredOneOf("subject_type", PrivacySubjectTypes.All);
        _ = RuleFor(c => c.SubjectId)
            .NotNull()
            .WithMessage("The subject id field is required.")
            .OverridePropertyName("subject_id");
        _ = RuleFor(c => c.RequesterReference).OptionalText("requester_reference", PrivacyDataSubjectRequest.ReferenceMaxLength);
        _ = RuleFor(c => c.Notes).OptionalText("notes", PrivacyDataSubjectRequest.NoteMaxLength);
    }
}
