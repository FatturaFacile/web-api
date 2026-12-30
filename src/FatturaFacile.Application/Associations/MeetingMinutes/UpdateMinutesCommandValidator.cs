// <copyright file="UpdateMinutesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.MeetingMinutes;

/// <summary>Validates <see cref="UpdateMinutesCommand"/>.</summary>
public sealed class UpdateMinutesCommandValidator : AbstractValidator<UpdateMinutesCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateMinutesCommandValidator"/> class.</summary>
    public UpdateMinutesCommandValidator()
    {
        _ = RuleFor(x => x.Title).NotEmpty().MaximumLength(255).When(x => x.Title is not null).OverridePropertyName("title");
        _ = RuleFor(x => x.Body).NotEmpty().MaximumLength(200000).When(x => x.Body is not null).OverridePropertyName("body");
    }
}
