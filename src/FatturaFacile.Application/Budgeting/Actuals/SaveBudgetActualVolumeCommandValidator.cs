// <copyright file="SaveBudgetActualVolumeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.Actuals;

/// <summary>Validates an actual volume.</summary>
public sealed class SaveBudgetActualVolumeCommandValidator : AbstractValidator<SaveBudgetActualVolumeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveBudgetActualVolumeCommandValidator"/> class.</summary>
    public SaveBudgetActualVolumeCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "account_id", command.AccountId, Presence.Required);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 500);
            ContractRules.Amount(failures, "quantity", command.Quantity, Presence.Required, 0m, 999_999_999_999m);
            if (!BudgetMonth.IsValid(command.Month.Value))
            {
                ContractRules.Add(failures, "month", "The month field must match the format Y-m.");
            }
        });
    }
}
