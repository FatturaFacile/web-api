// <copyright file="RequestAuthorizationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Validates <see cref="RequestAuthorizationCommand"/>.</summary>
public sealed class RequestAuthorizationCommandValidator : AbstractValidator<RequestAuthorizationCommand>
{
    private const int MaximumTitle = 255;

    private const int MaximumBody = 20000;

    /// <summary>Initializes a new instance of the <see cref="RequestAuthorizationCommandValidator"/> class.</summary>
    /// <param name="timeProvider">The clock.</param>
    public RequestAuthorizationCommandValidator(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);
        _ = RuleFor(x => x.Title).NotEmpty().MaximumLength(MaximumTitle).OverridePropertyName("title");
        _ = RuleFor(x => x.Body).NotEmpty().MaximumLength(MaximumBody).OverridePropertyName("body");
        _ = RuleFor(x => x.ValidUntil)
            .Must(day => day is null || day > DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime))
            .WithMessage("The date must be after today.")
            .OverridePropertyName("valid_until");
    }
}
