// <copyright file="CreateCsvProfileCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Treasury;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Treasury.Statements;

/// <summary>
/// Validates <see cref="CreateCsvProfileCommand"/>, worded like the Laravel "StoreCsvProfileRequest".
/// </summary>
public sealed class CreateCsvProfileCommandValidator : AbstractValidator<CreateCsvProfileCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateCsvProfileCommandValidator"/> class.
    /// </summary>
    public CreateCsvProfileCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "name", command.Name, Presence.Required, StatementCsvProfile.NameMaxLength);
            ContractRules.Text(failures, "account_iban", command.AccountIban, Presence.Optional, 34);
            TreasuryRules.CurrencyCode(failures, "currency", command.Currency);
            OneCharacter(failures, "delimiter", command.Delimiter);
            _ = ContractRules.Filled(failures, "has_header", command.HasHeader, Presence.Required);
            ContractRules.Text(failures, "date_format", command.DateFormat, Presence.Required, StatementCsvProfile.DateFormatMaxLength);
            OneCharacter(failures, "decimal_separator", command.DecimalSeparator);
            ContractRules.Text(failures, "thousands_separator", command.ThousandsSeparator, Presence.Optional, 1);
            CheckColumns(failures, command.Columns);
        });
    }

    private static void OneCharacter(ICollection<ValidationFailure> failures, string field, Optional<string?> value)
    {
        ContractRules.Text(failures, field, value, Presence.Required, int.MaxValue);
        if (value.Value is { Length: > 0 } text && text.Length != 1)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be 1 characters.");
        }
    }

    private static void CheckColumns(ICollection<ValidationFailure> failures, Optional<IReadOnlyDictionary<string, string?>?> value)
    {
        if (value.Value is not { } columns)
        {
            ContractRules.Add(failures, "columns", "The columns field is required.");
            return;
        }

        if (!columns.TryGetValue("booking_date", out var booking) || string.IsNullOrEmpty(booking))
        {
            ContractRules.Add(failures, "columns.booking_date", "The columns.booking date field is required.");
        }
    }
}
