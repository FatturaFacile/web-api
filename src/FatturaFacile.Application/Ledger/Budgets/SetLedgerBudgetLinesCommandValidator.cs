// <copyright file="SetLedgerBudgetLinesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// Validates <see cref="SetLedgerBudgetLinesCommand"/> (Laravel "SetLedgerBudgetLinesRequest"): one to 5000 lines, each with an existing
/// account, an optional existing cost center, a period from 1 to 12 and an amount of at most four decimals.
/// </summary>
public sealed class SetLedgerBudgetLinesCommandValidator : AbstractValidator<SetLedgerBudgetLinesCommand>
{
    /// <summary>
    /// The largest number of lines.
    /// </summary>
    public const int MaxLines = 5000;

    private readonly IRepository<LedgerAccount> _accounts;
    private readonly IRepository<CostCenter> _costCenters;

    /// <summary>
    /// Initializes a new instance of the <see cref="SetLedgerBudgetLinesCommandValidator"/> class.
    /// </summary>
    /// <param name="accounts">The account repository.</param>
    /// <param name="costCenters">The cost center repository.</param>
    public SetLedgerBudgetLinesCommandValidator(IRepository<LedgerAccount> accounts, IRepository<CostCenter> costCenters)
    {
        _accounts = accounts;
        _costCenters = costCenters;

        _ = RuleFor(c => c.Lines)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The lines field is required.")
            .Must(lines => lines!.Count >= 1)
            .WithMessage("The lines field must have at least 1 items.")
            .Must(lines => lines!.Count <= MaxLines)
            .WithMessage("The lines field must not have more than 5000 items.")
            .OverridePropertyName("lines");
        _ = When(c => c.Lines is { Count: > 0 and <= MaxLines }, () =>
            RuleFor(c => c.Lines!)
                .CustomAsync(ValidateLinesAsync));
    }

    private static string Key(int index, string field) =>
        "lines." + index.ToString(CultureInfo.InvariantCulture) + "." + field;

    private static bool HasAtMostFourDecimals(decimal value) => decimal.Round(value, LedgerBudgetLine.AmountDecimals, MidpointRounding.AwayFromZero) == value;

    private async Task ValidateLinesAsync(IReadOnlyList<LedgerBudgetLineInput> lines, ValidationContext<SetLedgerBudgetLinesCommand> context, CancellationToken cancellationToken)
    {
        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            await ValidateAccountAsync(line, index, context, cancellationToken).ConfigureAwait(false);
            await ValidateCostCenterAsync(line, index, context, cancellationToken).ConfigureAwait(false);
            if (line.PeriodNumber is not { } period)
            {
                context.AddFailure(Key(index, "period_number"), "The period number field is required.");
            }
            else if (period is < LedgerBudgetLine.FirstPeriod or > LedgerBudgetLine.LastPeriod)
            {
                context.AddFailure(Key(index, "period_number"), "The period number field must be between 1 and 12.");
            }

            if (line.Amount is not { } amount)
            {
                context.AddFailure(Key(index, "amount"), "The amount field is required.");
            }
            else if (!HasAtMostFourDecimals(amount))
            {
                context.AddFailure(Key(index, "amount"), "The amount field must have 0-4 decimal places.");
            }
        }
    }

    private async Task ValidateAccountAsync(LedgerBudgetLineInput line, int index, ValidationContext<SetLedgerBudgetLinesCommand> context, CancellationToken cancellationToken)
    {
        if (line.AccountId is not { } accountId)
        {
            context.AddFailure(Key(index, "account_id"), "The account id field is required.");
        }
        else if (!await _accounts.AnyAsync(a => a.Id == accountId, cancellationToken).ConfigureAwait(false))
        {
            context.AddFailure(Key(index, "account_id"), "The selected account id is invalid.");
        }
    }

    private async Task ValidateCostCenterAsync(LedgerBudgetLineInput line, int index, ValidationContext<SetLedgerBudgetLinesCommand> context, CancellationToken cancellationToken)
    {
        if (line.CostCenterId is { } costCenterId && !await _costCenters.AnyAsync(c => c.Id == costCenterId, cancellationToken).ConfigureAwait(false))
        {
            context.AddFailure(Key(index, "cost_center_id"), "The selected cost center id is invalid.");
        }
    }
}
