// <copyright file="GenerateRollingForecastCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Validates <see cref="GenerateRollingForecastCommand"/>.</summary>
public sealed class GenerateRollingForecastCommandValidator : AbstractValidator<GenerateRollingForecastCommand>
{
    private const decimal Limit = 99_999_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="GenerateRollingForecastCommandValidator"/> class.</summary>
    /// <param name="store">The plans.</param>
    public GenerateRollingForecastCommandValidator(BudgetPlanStore store)
    {
        this.Check((command, failures) =>
        {
            ClmValidation.Whole(failures, "cutoff_month", command.CutoffMonth, Presence.Required, 1, 12);
            ContractRules.OneOf(failures, "method", command.Method, Presence.Optional, BudgetContract.Methods);
            ContractRules.Text(failures, "code", command.Code, Presence.Optional, BudgetRules.CodeLength);
            if (command.Overrides.Values.Any(months => months.Any(m => m.Key is < 1 or > 12 || m.Value is < -Limit or > Limit)))
            {
                ContractRules.Add(failures, "overrides", "The overrides field must hold amounts for months 1 to 12.");
            }
        });
        this.CheckLookups((command, failures, cancellationToken) => BudgetRules.CheckCodeFreeAsync(failures, command.Code.Value, exceptId: null, store, cancellationToken));
    }
}
