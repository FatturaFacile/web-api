// <copyright file="GetBudgetAvailabilityQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Validates <see cref="GetBudgetAvailabilityQuery"/>.</summary>
public sealed class GetBudgetAvailabilityQueryValidator : AbstractValidator<GetBudgetAvailabilityQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetBudgetAvailabilityQueryValidator"/> class.</summary>
    public GetBudgetAvailabilityQueryValidator()
    {
        this.Check((query, failures) =>
        {
            _ = QueryRules.Date(failures, "date", query.Date);
            QueryRules.Uuid(failures, "account_id", query.AccountId);
            QueryRules.Uuid(failures, "cost_center_id", query.CostCenterId);
            QueryRules.Uuid(failures, "project_id", query.ProjectId);
        });
    }
}
