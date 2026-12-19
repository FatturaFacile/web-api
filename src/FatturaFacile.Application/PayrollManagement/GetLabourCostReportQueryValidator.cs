// <copyright file="GetLabourCostReportQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="GetLabourCostReportQuery"/>.</summary>
public sealed class GetLabourCostReportQueryValidator : AbstractValidator<GetLabourCostReportQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetLabourCostReportQueryValidator"/> class.</summary>
    public GetLabourCostReportQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            PayrollPeriodRules.CheckYear(query.Year, context);
            if (query.Month is < 1 or > 12)
            {
                context.AddFailure("month", "The month field must be between 1 and 12.");
            }

            if (query.GroupBy is not (null or GetLabourCostReportQuery.Departments or GetLabourCostReportQuery.Sites))
            {
                context.AddFailure("group_by", "The selected group by is invalid.");
            }
        });
    }
}
