// <copyright file="ListBudgetVersionsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Budgeting;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.Versions;

/// <summary>Validates <see cref="ListBudgetVersionsQuery"/>.</summary>
public sealed class ListBudgetVersionsQueryValidator : AbstractValidator<ListBudgetVersionsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListBudgetVersionsQueryValidator"/> class.</summary>
    public ListBudgetVersionsQueryValidator()
    {
        this.Check((query, failures) =>
    {
        var filter = query.Filter;
        QueryRules.WholeNumber(failures, "fiscal_year", filter.FiscalYear, required: false, int.MinValue, int.MaxValue);
        if (!string.IsNullOrEmpty(filter.Status))
        {
            ContractRules.OneOf(failures, "status", new Optional<string?>(filter.Status), Presence.Optional, BudgetVersionStatuses.All);
        }

        if (!string.IsNullOrEmpty(filter.VersionType))
        {
            ContractRules.OneOf(failures, "version_type", new Optional<string?>(filter.VersionType), Presence.Optional, BudgetVersionTypes.All);
        }
    });
    }
}
