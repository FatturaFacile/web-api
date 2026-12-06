// <copyright file="ExtendDsarRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;
using FluentValidation;

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// Validates <see cref="ExtendDsarRequestCommand"/> with the rules of Laravel "ExtendDsarRequest".
/// </summary>
public sealed class ExtendDsarRequestCommandValidator : AbstractValidator<ExtendDsarRequestCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExtendDsarRequestCommandValidator"/> class.
    /// </summary>
    public ExtendDsarRequestCommandValidator()
    {
        _ = RuleFor(c => c.Days)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The days field is required.")
            .GreaterThanOrEqualTo(1)
            .WithMessage("The days field must be at least 1.")
            .LessThanOrEqualTo(DsarRequest.MaxExtensionDays)
            .WithMessage("The days field must not be greater than 60.")
            .OverridePropertyName("days");
        _ = RuleFor(c => c.Justification)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The justification field is required.")
            .MaximumLength(2000)
            .WithMessage("The justification field must not be greater than 2000 characters.")
            .OverridePropertyName("justification");
    }
}
