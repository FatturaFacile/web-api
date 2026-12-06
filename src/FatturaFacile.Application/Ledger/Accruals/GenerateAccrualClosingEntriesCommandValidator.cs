// <copyright file="GenerateAccrualClosingEntriesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// Validates <see cref="GenerateAccrualClosingEntriesCommand"/> (Laravel "GenerateAccrualClosingEntriesRequest").
/// </summary>
public sealed class GenerateAccrualClosingEntriesCommandValidator : AbstractValidator<GenerateAccrualClosingEntriesCommand>
{
    private readonly IRepository<FiscalYear> _years;
    private readonly IRepository<LedgerAccount> _accounts;

    /// <summary>
    /// Initializes a new instance of the <see cref="GenerateAccrualClosingEntriesCommandValidator"/> class.
    /// </summary>
    /// <param name="years">The fiscal year repository.</param>
    /// <param name="accounts">The account repository.</param>
    public GenerateAccrualClosingEntriesCommandValidator(IRepository<FiscalYear> years, IRepository<LedgerAccount> accounts)
    {
        _years = years;
        _accounts = accounts;

        _ = When(c => c.FiscalYearId is not null, () =>
            RuleFor(c => c.FiscalYearId)
                .MustAsync(YearExistsAsync)
                .WithMessage("The selected fiscal year id is invalid.")
                .OverridePropertyName("fiscal_year_id"));
        _ = When(c => c.Year is not null, () =>
            RuleFor(c => c.Year)
                .Cascade(CascadeMode.Stop)
                .GreaterThanOrEqualTo(1900)
                .WithMessage("The year field must be at least 1900.")
                .LessThanOrEqualTo(2100)
                .WithMessage("The year field must not be greater than 2100.")
                .OverridePropertyName("year"));
        _ = When(c => c.ItemKeys is not null, () =>
            RuleFor(c => c.ItemKeys).Custom(ValidateItemKeys));
        _ = When(c => c.BalanceSheetAccounts is not null, () =>
            RuleFor(c => c.BalanceSheetAccounts).CustomAsync(ValidateBalanceSheetAccountsAsync));
    }

    private static void ValidateItemKeys(IReadOnlyList<AccrualItemKey>? keys, ValidationContext<GenerateAccrualClosingEntriesCommand> context)
    {
        for (var index = 0; index < keys!.Count; index++)
        {
            var prefix = "item_keys." + index.ToString(CultureInfo.InvariantCulture) + ".";
            if (string.IsNullOrEmpty(keys[index].SourceType))
            {
                context.AddFailure(prefix + "source_type", "The " + prefix + "source_type field is required when item keys is present.");
            }
            else if (!AccrualSourceTypes.IsValid(keys[index].SourceType))
            {
                context.AddFailure(prefix + "source_type", "The selected " + prefix + "source_type is invalid.");
            }

            if (keys[index].SourceLineId is null)
            {
                context.AddFailure(prefix + "source_line_id", "The " + prefix + "source_line_id field is required when item keys is present.");
            }
        }
    }

    private async Task ValidateBalanceSheetAccountsAsync(IReadOnlyDictionary<string, Guid?>? accounts, ValidationContext<GenerateAccrualClosingEntriesCommand> context, CancellationToken cancellationToken)
    {
        foreach (var (type, accountId) in accounts!)
        {
            var key = "balance_sheet_accounts." + type;
            if (!AccrualTypes.IsValid(type))
            {
                context.AddFailure("balance_sheet_accounts", "The balance sheet accounts field must be an array.");
            }
            else if (accountId is { } id && !await _accounts.AnyAsync(a => a.Id == id, cancellationToken).ConfigureAwait(false))
            {
                context.AddFailure(key, "The selected " + key + " is invalid.");
            }
        }
    }

    private async Task<bool> YearExistsAsync(Guid? id, CancellationToken cancellationToken) =>
        id is { } value && await _years.AnyAsync(y => y.Id == value, cancellationToken).ConfigureAwait(false);
}
