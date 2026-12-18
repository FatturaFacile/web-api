// <copyright file="ListWipRunsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProjectManagement.Timesheets;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Wip;

/// <summary>Validates <see cref="ListWipRunsQuery"/>.</summary>
public sealed class ListWipRunsQueryValidator : AbstractValidator<ListWipRunsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListWipRunsQueryValidator"/> class.</summary>
    public ListWipRunsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            TimesheetRules.OptionalDate(failures, "period_end_date", query.PeriodEndDate);
            if (!string.IsNullOrEmpty(query.ProjectId) && !Guid.TryParse(query.ProjectId, out _))
            {
                ContractRules.Add(failures, "project_id", "The project id field must be a valid UUID.");
            }
        });
    }
}
