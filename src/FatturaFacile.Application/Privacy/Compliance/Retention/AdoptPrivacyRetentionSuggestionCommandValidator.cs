// <copyright file="AdoptPrivacyRetentionSuggestionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;
using FluentValidation;

namespace FatturaFacile.Application.Privacy.Compliance.Retention;

/// <summary>
/// Validates <see cref="AdoptPrivacyRetentionSuggestionCommand"/>.
/// </summary>
public sealed class AdoptPrivacyRetentionSuggestionCommandValidator : AbstractValidator<AdoptPrivacyRetentionSuggestionCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AdoptPrivacyRetentionSuggestionCommandValidator"/> class.
    /// </summary>
    public AdoptPrivacyRetentionSuggestionCommandValidator()
    {
        _ = RuleFor(c => c.Confirm)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The confirm field is required.")
            .Must(value => value == true)
            .WithMessage("The confirm field must be accepted.");
        _ = RuleFor(c => c.RetentionDays)
            .GreaterThanOrEqualTo(1)
            .WithMessage("The retention days field must be at least 1.")
            .LessThanOrEqualTo(PrivacyRetentionPolicy.MaxRetentionDays)
            .WithMessage($"The retention days field must not be greater than {PrivacyRetentionPolicy.MaxRetentionDays}.")
            .OverridePropertyName("retention_days");
    }
}
