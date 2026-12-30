// <copyright file="GetGoldenSignalsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Observability;

/// <summary>Validates <see cref="GetGoldenSignalsQuery"/>.</summary>
public sealed class GetGoldenSignalsQueryValidator : AbstractValidator<GetGoldenSignalsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetGoldenSignalsQueryValidator"/> class.</summary>
    public GetGoldenSignalsQueryValidator()
    {
        _ = RuleFor(q => q.WindowMinutes).Must(v => NumberText.Within(v, 5, 1440)).WithMessage("The window must be from 5 to 1440 minutes.").OverridePropertyName("window_minutes");
        _ = RuleFor(q => q.Points).Must(v => NumberText.Within(v, 5, 120)).WithMessage("The points must be a number from 5 to 120.").OverridePropertyName("points");
    }
}
