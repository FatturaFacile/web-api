// <copyright file="ImportStatementLinesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Treasury.Reconciliations;

/// <summary>
/// Validates <see cref="ImportStatementLinesCommand"/>, worded like the Laravel "ImportStatementRequest".
/// </summary>
public sealed class ImportStatementLinesCommandValidator : AbstractValidator<ImportStatementLinesCommand>
{
    /// <summary>The formats a statement may come in.</summary>
    public static readonly IReadOnlyList<string> Formats = ["CAMT_053", "CAMT_052", "MT940", "MT942", "CSV"];

    private const int ReferenceMaxLength = 100;
    private const int NameMaxLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="ImportStatementLinesCommandValidator"/> class.
    /// </summary>
    /// <param name="bankAccounts">The bank accounts.</param>
    public ImportStatementLinesCommandValidator(IRepository<BankAccount> bankAccounts)
    {
        ArgumentNullException.ThrowIfNull(bankAccounts);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "bank_account_id", command.BankAccountId, Presence.Required);
            ContractRules.Text(failures, "statement_number", command.StatementNumber, Presence.Optional, ImportStatementLinesCommand.NumberMaxLength);
            _ = ContractRules.Filled(failures, "statement_date", command.StatementDate, Presence.Optional);
            ContractRules.OneOf(failures, "format", command.Format, Presence.Optional, Formats);
            _ = ContractRules.Filled(failures, "opening_balance", command.OpeningBalance, Presence.Optional);
            _ = ContractRules.Filled(failures, "closing_balance", command.ClosingBalance, Presence.Optional);
            CheckLines(failures, command.Lines);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.BankAccountId.Value is { } id && !await bankAccounts.AnyAsync(a => a.Id == id, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "bank_account_id", $"The selected {ContractRules.Label("bank_account_id")} is invalid.");
            }
        });
    }

    private static void CheckLines(ICollection<ValidationFailure> failures, Optional<IReadOnlyList<StatementLineInput>?> value)
    {
        if (value.Value is not { } lines)
        {
            ContractRules.Add(failures, "lines", "The lines field is required.");
            return;
        }

        if (lines.Count == 0)
        {
            ContractRules.Add(failures, "lines", "The lines field must have at least 1 items.");
        }

        for (var index = 0; index < lines.Count; index++)
        {
            CheckLine(failures, "lines." + index.ToString(CultureInfo.InvariantCulture) + ".", lines[index]);
        }
    }

    private static void CheckLine(ICollection<ValidationFailure> failures, string prefix, StatementLineInput line)
    {
        if (line.Amount is null)
        {
            ContractRules.Add(failures, prefix + "amount", $"The {ContractRules.Label(prefix + "amount")} field is required.");
        }
        else if (line.Amount == 0m)
        {
            ContractRules.Add(failures, prefix + "amount", $"The {ContractRules.Label(prefix + "amount")} field must not be 0.");
        }

        ContractRules.Text(failures, prefix + "bank_reference", new Optional<string?>(line.BankReference), Presence.Optional, ReferenceMaxLength);
        ContractRules.Text(failures, prefix + "customer_reference", new Optional<string?>(line.CustomerReference), Presence.Optional, ReferenceMaxLength);
        ContractRules.Text(failures, prefix + "counterparty_name", new Optional<string?>(line.CounterpartyName), Presence.Optional, NameMaxLength);
        ContractRules.Text(failures, prefix + "counterparty_iban", new Optional<string?>(line.CounterpartyIban), Presence.Optional, BankAccount.IbanMaxLength);
    }
}
