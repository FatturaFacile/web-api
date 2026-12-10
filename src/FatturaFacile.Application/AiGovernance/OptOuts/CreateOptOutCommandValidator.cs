// <copyright file="CreateOptOutCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;
using FluentValidation;

namespace FatturaFacile.Application.AiGovernance.OptOuts;

/// <summary>
/// Validates <see cref="CreateOptOutCommand"/>.
/// </summary>
public sealed class CreateOptOutCommandValidator : AbstractValidator<CreateOptOutCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateOptOutCommandValidator"/> class.</summary>
    public CreateOptOutCommandValidator()
    {
        _ = RuleFor(c => c.SubjectType)
            .NotNull()
            .WithMessage("The subject type field is required.")
            .OverridePropertyName("subject_type");
        _ = RuleFor(c => c.SubjectType)
            .Must(value => OptOutSubjectTypes.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected subject type is invalid.")
            .When(c => c.SubjectType is not null)
            .OverridePropertyName("subject_type");
        _ = RuleFor(c => c.SubjectId)
            .NotNull()
            .WithMessage("The subject id field is required.")
            .OverridePropertyName("subject_id");
        _ = RuleFor(c => c.Reason)
            .MaximumLength(AiOptOut.ReasonMaxLength)
            .WithMessage("The reason field must not be greater than 500 characters.");
    }
}
