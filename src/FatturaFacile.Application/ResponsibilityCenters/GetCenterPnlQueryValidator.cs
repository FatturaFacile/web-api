// <copyright file="GetCenterPnlQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Validates <see cref="GetCenterPnlQuery"/>.</summary>
public sealed class GetCenterPnlQueryValidator : AbstractValidator<GetCenterPnlQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetCenterPnlQueryValidator"/> class.</summary>
    public GetCenterPnlQueryValidator()
    {
        _ = RuleFor(q => q.To)
            .Must((query, to) => query.From is null || to is null || to >= query.From)
            .OverridePropertyName("to")
            .WithMessage("The to field must be a date after or equal to from.");
    }
}
