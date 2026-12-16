// <copyright file="GetBudgetDashboardQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.Dashboard;

/// <summary>Validates the overview.</summary>
public sealed class GetBudgetDashboardQueryValidator : AbstractValidator<GetBudgetDashboardQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetBudgetDashboardQueryValidator"/> class.</summary>
    public GetBudgetDashboardQueryValidator()
    {
        this.Check((query, failures) =>
        {
            QueryRules.Uuid(failures, "version_id", query.VersionId);
            QueryRules.WholeNumber(failures, "through_period", query.ThroughPeriod, required: false, 0, 12);
        });
    }
}
