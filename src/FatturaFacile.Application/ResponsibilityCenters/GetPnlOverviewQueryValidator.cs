// <copyright file="GetPnlOverviewQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Validates <see cref="GetPnlOverviewQuery"/>.</summary>
public sealed class GetPnlOverviewQueryValidator : AbstractValidator<GetPnlOverviewQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetPnlOverviewQueryValidator"/> class.</summary>
    public GetPnlOverviewQueryValidator()
    {
        _ = RuleFor(q => q.To)
            .Must((query, to) => query.From is null || to is null || to >= query.From)
            .OverridePropertyName("to")
            .WithMessage("The to field must be a date after or equal to from.");
    }
}
