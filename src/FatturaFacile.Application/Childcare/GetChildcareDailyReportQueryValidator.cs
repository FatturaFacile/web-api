// <copyright file="GetChildcareDailyReportQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="GetChildcareDailyReportQuery"/>.</summary>
public sealed class GetChildcareDailyReportQueryValidator : AbstractValidator<GetChildcareDailyReportQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetChildcareDailyReportQueryValidator"/> class.</summary>
    public GetChildcareDailyReportQueryValidator()
    {
        _ = RuleFor(x => x.Date).Must(date => string.IsNullOrEmpty(date) || ChildcareDateRules.TryParse(date, out _)).WithMessage("The date must have the format yyyy-MM-dd.");
    }
}
