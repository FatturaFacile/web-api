// <copyright file="GetPayrollReconciliationQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.TimeRules;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>Validates <see cref="GetPayrollReconciliationQuery"/>.</summary>
public sealed class GetPayrollReconciliationQueryValidator : AbstractValidator<GetPayrollReconciliationQuery>
{
    /// <summary>The most anomalies of a page.</summary>
    public const int MaximumPerPage = 200;

    /// <summary>Initializes a new instance of the <see cref="GetPayrollReconciliationQueryValidator"/> class.</summary>
    public GetPayrollReconciliationQueryValidator()
    {
        this.Check<GetPayrollReconciliationQuery>((query, failures) =>
        {
            TimeRulesValidation.Period(failures, query.Year, query.Month);
            ContractRules.OneOf(failures, "severity", new Optional<string?>(query.Severity), Presence.Optional, ReconciliationAnomalyCodes.Severities);
            ContractRules.OneOf(failures, "code", new Optional<string?>(query.Code), Presence.Optional, ReconciliationAnomalyCodes.All);
            if (query.Page is < 1)
            {
                ContractRules.Add(failures, "page", "The page field must be at least 1.");
            }

            if (query.PerPage is < 1 or > MaximumPerPage)
            {
                ContractRules.Add(failures, "per_page", $"The per page field must be between 1 and {MaximumPerPage}.");
            }
        });
    }
}
