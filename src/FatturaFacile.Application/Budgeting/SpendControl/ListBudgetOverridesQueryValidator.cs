// <copyright file="ListBudgetOverridesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Budgeting;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Validates <see cref="ListBudgetOverridesQuery"/>.</summary>
public sealed class ListBudgetOverridesQueryValidator : AbstractValidator<ListBudgetOverridesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListBudgetOverridesQueryValidator"/> class.</summary>
    public ListBudgetOverridesQueryValidator()
    {
        this.Check((query, failures) =>
        {
            QueryRules.OneOf(failures, "status", query.Status, BudgetOverrideStatuses.All);
            QueryRules.OneOf(failures, "scope", query.Scope, BudgetOverrideScopes.All);
            QueryRules.Uuid(failures, "source_id", query.SourceId);
        });
    }
}
