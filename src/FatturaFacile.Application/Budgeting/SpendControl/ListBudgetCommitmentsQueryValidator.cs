// <copyright file="ListBudgetCommitmentsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Budgeting;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Validates <see cref="ListBudgetCommitmentsQuery"/>.</summary>
public sealed class ListBudgetCommitmentsQueryValidator : AbstractValidator<ListBudgetCommitmentsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListBudgetCommitmentsQueryValidator"/> class.</summary>
    public ListBudgetCommitmentsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            QueryRules.OneOf(failures, "status", query.Status, BudgetCommitmentStatuses.All);
            QueryRules.OneOf(failures, "source_type", query.SourceType, BudgetSourceTypes.All);
            QueryRules.WholeNumber(failures, "fiscal_year", query.FiscalYear, required: false, 1900, 9999);
            QueryRules.Uuid(failures, "cost_center_id", query.CostCenterId);
            QueryRules.Uuid(failures, "project_id", query.ProjectId);
        });
    }
}
