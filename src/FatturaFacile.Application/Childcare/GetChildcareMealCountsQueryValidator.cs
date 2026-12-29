// <copyright file="GetChildcareMealCountsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="GetChildcareMealCountsQuery"/>.</summary>
public sealed class GetChildcareMealCountsQueryValidator : AbstractValidator<GetChildcareMealCountsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetChildcareMealCountsQueryValidator"/> class.</summary>
    public GetChildcareMealCountsQueryValidator()
    {
        _ = RuleFor(x => x.Date).Must(date => ChildcareDateRules.TryParse(date, out _)).WithMessage("The date must have the format yyyy-MM-dd.");
    }
}
