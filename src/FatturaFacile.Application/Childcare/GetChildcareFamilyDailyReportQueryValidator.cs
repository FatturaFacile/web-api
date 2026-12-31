// <copyright file="GetChildcareFamilyDailyReportQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="GetChildcareFamilyDailyReportQuery"/>.</summary>
public sealed class GetChildcareFamilyDailyReportQueryValidator : AbstractValidator<GetChildcareFamilyDailyReportQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetChildcareFamilyDailyReportQueryValidator"/> class.</summary>
    public GetChildcareFamilyDailyReportQueryValidator()
    {
        _ = RuleFor(x => x.Date)
            .Must(value => ChildcareDateRules.TryParse(value, out _))
            .WithMessage("The date must have the format yyyy-MM-dd.");
    }
}
