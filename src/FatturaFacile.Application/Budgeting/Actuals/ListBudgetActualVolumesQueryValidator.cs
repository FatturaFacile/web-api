// <copyright file="ListBudgetActualVolumesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.Actuals;

/// <summary>Validates the list of the actual volumes.</summary>
public sealed class ListBudgetActualVolumesQueryValidator : AbstractValidator<ListBudgetActualVolumesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListBudgetActualVolumesQueryValidator"/> class.</summary>
    public ListBudgetActualVolumesQueryValidator()
    {
        this.Check((query, failures) =>
        {
            QueryRules.Uuid(failures, "account_id", query.Filter.AccountId);
            QueryRules.Uuid(failures, "cost_center_id", query.Filter.CostCenterId);
            QueryRules.Uuid(failures, "project_id", query.Filter.ProjectId);
            if (!string.IsNullOrEmpty(query.Filter.Month) && !BudgetMonth.IsValid(query.Filter.Month))
            {
                ContractRules.Add(failures, "month", "The month field must match the format Y-m.");
            }
        });
    }
}
