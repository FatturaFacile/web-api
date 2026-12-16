// <copyright file="SaveBudgetGridCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Budgeting.Cells;

/// <summary>Validates <see cref="SaveBudgetGridCommand"/>.</summary>
public sealed class SaveBudgetGridCommandValidator : AbstractValidator<SaveBudgetGridCommand>
{
    private const int MaxCells = 1000;

    private const decimal MaxAmount = 9_999_999_999_999m;

    private const decimal MaxQuantity = 999_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="SaveBudgetGridCommandValidator"/> class.</summary>
    public SaveBudgetGridCommandValidator()
    {
        this.Check((command, failures) => Check(failures, command.Cells.Value));
    }

    private static void Check(ICollection<ValidationFailure> failures, IReadOnlyList<BudgetGridCellFields>? cells)
    {
        if (cells is not { Count: > 0 and <= MaxCells })
        {
            ContractRules.Add(failures, "cells", "The cells field must have between 1 and 1000 items.");
            return;
        }

        for (var index = 0; index < cells.Count; index++)
        {
            var cell = cells[index];
            var prefix = "cells." + index.ToString(CultureInfo.InvariantCulture) + ".";
            _ = ContractRules.Filled(failures, prefix + "account_id", cell.AccountId, Presence.Required);
            ClmValidation.Whole(failures, prefix + "slot", cell.Slot, Presence.Required, 1, 12);
            ContractRules.Amount(failures, prefix + "amount", cell.Amount, Presence.Required, 0m, MaxAmount);
            ContractRules.Amount(failures, prefix + "quantity", cell.Quantity, Presence.Optional, 0m, MaxQuantity);
            ContractRules.Amount(failures, prefix + "unit_price", cell.UnitPrice, Presence.Optional, 0m, MaxQuantity);
            ContractRules.Text(failures, prefix + "notes", cell.Notes, Presence.Optional, 500);
        }
    }
}
