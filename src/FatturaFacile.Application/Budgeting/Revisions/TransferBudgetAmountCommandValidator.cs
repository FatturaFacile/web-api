// <copyright file="TransferBudgetAmountCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Budgeting.Revisions;

/// <summary>Validates <see cref="TransferBudgetAmountCommand"/>.</summary>
public sealed class TransferBudgetAmountCommandValidator : AbstractValidator<TransferBudgetAmountCommand>
{
    /// <summary>Initializes a new instance of the <see cref="TransferBudgetAmountCommandValidator"/> class.</summary>
    public TransferBudgetAmountCommandValidator()
    {
        this.Check((command, failures) =>
        {
            CheckEnd(failures, "from", command.From);
            CheckEnd(failures, "to", command.To);
            ClmValidation.Whole(failures, "period", command.Period, Presence.Required, 1, 12);
            ContractRules.Amount(failures, "amount", command.Amount, Presence.Required, 0.01m, 9_999_999_999_999m);
            ContractRules.Text(failures, "comment", command.Comment, Presence.Optional, 1000);
        });
    }

    private static void CheckEnd(ICollection<ValidationFailure> failures, string name, BudgetTransferEnd? end)
    {
        if (end is null)
        {
            ContractRules.Add(failures, name, $"The {name} field is required.");
            return;
        }

        _ = ContractRules.Filled(failures, name + ".account_id", end.AccountId, Presence.Required);
    }
}
