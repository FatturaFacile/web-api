// <copyright file="GetChildAllowanceOverviewQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="GetChildAllowanceOverviewQuery"/>.</summary>
public sealed class GetChildAllowanceOverviewQueryValidator : AbstractValidator<GetChildAllowanceOverviewQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetChildAllowanceOverviewQueryValidator"/> class.</summary>
    public GetChildAllowanceOverviewQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            PayrollPeriodRules.CheckYear(query.Year, context);
            PayrollPeriodRules.CheckMonth(query.Month, context);
        });
    }
}
