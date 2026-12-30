// <copyright file="CreateIntercompanyManualAdjustmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Validates <see cref="CreateIntercompanyManualAdjustmentCommand"/>.
/// </summary>
public sealed class CreateIntercompanyManualAdjustmentCommandValidator : AbstractValidator<CreateIntercompanyManualAdjustmentCommand>
{
    private const int MinLines = 2;
    private const int MaxLines = 100;
    private const int CodeMaxLength = 40;
    private const int NameMaxLength = 190;
    private const decimal MaxAmount = 1_000_000_000_000m;

    private static readonly string[] AccountTypes =
    [
        LedgerAccountTypes.Asset, LedgerAccountTypes.Wip, LedgerAccountTypes.Liability, LedgerAccountTypes.Equity,
        LedgerAccountTypes.Revenue, LedgerAccountTypes.Cogs, LedgerAccountTypes.Expense,
    ];

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateIntercompanyManualAdjustmentCommandValidator"/> class.
    /// </summary>
    public CreateIntercompanyManualAdjustmentCommandValidator()
    {
        _ = RuleFor(c => c.Reference)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("The reference field is required.")
            .Must(v => string.IsNullOrWhiteSpace(v) || v.Trim().Length is >= 2 and <= 120).WithMessage("The reference field must be between 2 and 120 characters.")
            .OverridePropertyName("reference");
        _ = RuleFor(c => c.Reason)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("The reason field is required.")
            .Must(v => string.IsNullOrWhiteSpace(v) || v.Trim().Length is >= 10 and <= 500).WithMessage("The reason field must be between 10 and 500 characters.")
            .OverridePropertyName("reason");
        _ = RuleFor(c => c.Lines)
            .Must(v => v is { Count: >= MinLines and <= MaxLines }).WithMessage("The lines field must have between 2 and 100 items.")
            .OverridePropertyName("lines");
        _ = RuleFor(c => c).Custom(CheckLines);
    }

    private static void CheckLines(CreateIntercompanyManualAdjustmentCommand command, ValidationContext<CreateIntercompanyManualAdjustmentCommand> context)
    {
        if (command.Lines is not { Count: <= MaxLines } lines)
        {
            return;
        }

        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            var prefix = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
            if (string.IsNullOrWhiteSpace(line.AccountCode) || line.AccountCode.Length > CodeMaxLength)
            {
                context.AddFailure(prefix + "account_code", "The account code field is required and must not be longer than 40 characters.");
            }

            if (line.AccountName is { Length: > NameMaxLength })
            {
                context.AddFailure(prefix + "account_name", "The account name field must not be longer than 190 characters.");
            }

            if (line.AccountType is null || !AccountTypes.Contains(line.AccountType, StringComparer.Ordinal))
            {
                context.AddFailure(prefix + "account_type", "The selected account type is invalid.");
            }

            if (line.Debit is < 0m or > MaxAmount)
            {
                context.AddFailure(prefix + "debit", "The debit field must be between 0 and 1000000000000.");
            }

            if (line.Credit is < 0m or > MaxAmount)
            {
                context.AddFailure(prefix + "credit", "The credit field must be between 0 and 1000000000000.");
            }
        }
    }
}
