// <copyright file="ExtendRfqDeadlineCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Validates <see cref="ExtendRfqDeadlineCommand"/> (Laravel "ExtendRfqDeadlineRequest").
/// </summary>
public sealed class ExtendRfqDeadlineCommandValidator : AbstractValidator<ExtendRfqDeadlineCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExtendRfqDeadlineCommandValidator"/> class.
    /// </summary>
    /// <param name="clock">The clock.</param>
    public ExtendRfqDeadlineCommandValidator(IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        _ = RuleFor(c => c.SubmissionDeadline)
            .NotNull()
            .WithMessage("The submission deadline field is required.")
            .OverridePropertyName("submission_deadline");
        _ = RuleFor(c => c.SubmissionDeadline)
            .Must(deadline => deadline is not { } value || value > clock.UtcNow)
            .WithMessage("The submission deadline field must be a date after now.")
            .OverridePropertyName("submission_deadline");
    }
}
