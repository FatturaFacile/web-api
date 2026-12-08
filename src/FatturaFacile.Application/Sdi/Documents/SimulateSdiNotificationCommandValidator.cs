// <copyright file="SimulateSdiNotificationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sdi;
using FluentValidation;

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// Validates <see cref="SimulateSdiNotificationCommand"/>.
/// </summary>
public sealed class SimulateSdiNotificationCommandValidator : AbstractValidator<SimulateSdiNotificationCommand>
{
    private const int ErrorCodeMaxLength = 10;
    private const int DescriptionMaxLength = 500;

    /// <summary>
    /// Initializes a new instance of the <see cref="SimulateSdiNotificationCommandValidator"/> class.
    /// </summary>
    public SimulateSdiNotificationCommandValidator()
    {
        _ = RuleFor(c => c.Type)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The type field is required.")
            .Must(type => SdiNotificationTypes.All.Contains(type, StringComparer.Ordinal))
            .WithMessage("The selected type is invalid.")
            .OverridePropertyName("type");
        _ = RuleFor(c => c.Outcome)
            .Must(outcome => string.Equals(outcome, "EC01", StringComparison.Ordinal) || string.Equals(outcome, "EC02", StringComparison.Ordinal))
            .WithMessage("The selected outcome is invalid.")
            .When(c => !string.IsNullOrEmpty(c.Outcome))
            .OverridePropertyName("outcome");
        _ = RuleFor(c => c.ErrorCode)
            .MaximumLength(ErrorCodeMaxLength)
            .WithMessage("The error code field must not be greater than 10 characters.")
            .OverridePropertyName("error_code");
        _ = RuleFor(c => c.ErrorDescription)
            .MaximumLength(DescriptionMaxLength)
            .WithMessage("The error description field must not be greater than 500 characters.")
            .OverridePropertyName("error_description");
    }
}
