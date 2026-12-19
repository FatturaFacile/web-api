// <copyright file="ImportCardTransactionsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Validates <see cref="ImportCardTransactionsCommand"/>.</summary>
public sealed class ImportCardTransactionsCommandValidator : AbstractValidator<ImportCardTransactionsCommand>
{
    private const int MaxRows = 1000;

    /// <summary>Initializes a new instance of the <see cref="ImportCardTransactionsCommandValidator"/> class.</summary>
    public ImportCardTransactionsCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.CardAccountId is null)
            {
                context.AddFailure("card_account_id", "The card account id field is required.");
            }

            if (command.Transactions is not { Count: > 0 } rows)
            {
                context.AddFailure("transactions", "The transactions field is required.");
                return;
            }

            if (rows.Count > MaxRows)
            {
                context.AddFailure("transactions", "The transactions field must not have more than 1000 items.");
            }

            for (var index = 0; index < rows.Count; index++)
            {
                ValidateRow(rows[index], $"transactions.{index.ToString(CultureInfo.InvariantCulture)}", context);
            }
        });
    }

    private static void ValidateRow(ExpenseCardTransactionInput row, string path, FluentValidation.ValidationContext<ImportCardTransactionsCommand> context)
    {
        if (row.ExternalId is { Length: > 80 })
        {
            context.AddFailure($"{path}.external_id", $"The {path}.external_id field must not be greater than 80 characters.");
        }

        if (string.IsNullOrWhiteSpace(row.MerchantName))
        {
            context.AddFailure($"{path}.merchant_name", $"The {path}.merchant_name field is required.");
        }
        else if (row.MerchantName.Length > 200)
        {
            context.AddFailure($"{path}.merchant_name", $"The {path}.merchant_name field must not be greater than 200 characters.");
        }

        if (row.TransactionDate is null)
        {
            context.AddFailure($"{path}.transaction_date", $"The {path}.transaction_date field is required.");
        }

        if (row.Amount is null)
        {
            context.AddFailure($"{path}.amount", $"The {path}.amount field is required.");
        }
        else if (row.Amount <= 0m)
        {
            context.AddFailure($"{path}.amount", $"The {path}.amount field must be greater than 0.");
        }

        if (row.Currency is { } currency && currency.Length != 3)
        {
            context.AddFailure($"{path}.currency", $"The {path}.currency field must be 3 characters.");
        }
    }
}
