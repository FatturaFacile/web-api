// <copyright file="RegisterEffectCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>The rules of <see cref="RegisterEffectCommand"/> (Laravel "RegisterEffectRequest").</summary>
public sealed class RegisterEffectCommandValidator : AbstractValidator<RegisterEffectCommand>
{
    private const decimal MaxAmount = 9_999_999_999m;
    private const int MaxAllocations = 100;
    private const int MaxValueDays = 30;

    private static readonly string[] Currencies = ["EUR", "CHF"];

    /// <summary>
    /// Initializes a new instance of the <see cref="RegisterEffectCommandValidator"/> class.
    /// </summary>
    /// <param name="bankAccounts">The bank accounts.</param>
    /// <param name="clock">The clock.</param>
    public RegisterEffectCommandValidator(IRepository<BankAccount> bankAccounts, IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(bankAccounts);
        ArgumentNullException.ThrowIfNull(clock);
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "effect_type", command.EffectType, Presence.Required, EffectTypes.All);
            ContractRules.Text(failures, "effect_number", command.EffectNumber, Presence.Required, PortfolioEffect.NumberMaxLength);
            _ = ContractRules.Filled(failures, "issue_date", command.IssueDate, Presence.Required);
            _ = ContractRules.Filled(failures, "due_date", command.DueDate, Presence.Required);
            ClmValidation.NotBefore(failures, "due_date", command.DueDate.Value, command.IssueDate.Value, "issue_date");
            if (command.ReceivedOn.Value is { } received && received > DateOnly.FromDateTime(clock.UtcNow))
            {
                ContractRules.Add(failures, "received_on", "The received on field must be a date before or equal to today.");
            }

            ContractRules.Amount(failures, "amount", command.Amount, Presence.Required, 0m, MaxAmount, minExclusive: true);
            ContractRules.OneOf(failures, "currency", command.Currency, Presence.Optional, Currencies);
            ClmValidation.Whole(failures, "value_days", command.ValueDays, Presence.Optional, 0, MaxValueDays);
            EffectDetailRules.Check(failures, command);
            CheckParties(failures, command);
            CheckAllocations(failures, command);
        });
        this.CheckLookups((command, failures, cancellationToken) =>
            EffectDetailRules.CheckBankAccountAsync(failures, command.BankAccountId, bankAccounts, cancellationToken));
    }

    private static bool IsPayable(RegisterEffectCommand command) => string.Equals(command.EffectType.Value, EffectTypes.PayableBill, StringComparison.Ordinal);

    private static void CheckParties(ICollection<ValidationFailure> failures, RegisterEffectCommand command)
    {
        var (required, prohibited) = IsPayable(command)
            ? (("supplier_id", command.SupplierId), ("customer_id", command.CustomerId))
            : (("customer_id", command.CustomerId), ("supplier_id", command.SupplierId));
        _ = ContractRules.Filled(failures, required.Item1, required.Item2, Presence.Required);
        if (prohibited.Item2.Value is not null)
        {
            ContractRules.Add(failures, prohibited.Item1, $"The {ContractRules.Label(prohibited.Item1)} field is prohibited.");
        }
    }

    private static void CheckAllocations(ICollection<ValidationFailure> failures, RegisterEffectCommand command)
    {
        if (command.Allocations.Value is not { } rows)
        {
            return;
        }

        if (rows.Count > MaxAllocations)
        {
            ContractRules.Add(failures, "allocations", "The allocations field must not have more than 100 items.");
        }

        var (needed, forbidden) = IsPayable(command) ? ("ap_open_item_id", "invoice_installment_id") : ("invoice_installment_id", "ap_open_item_id");
        for (var index = 0; index < rows.Count; index++)
        {
            var row = rows[index];
            var prefix = "allocations." + index.ToString(CultureInfo.InvariantCulture) + ".";
            var (wanted, unwanted) = IsPayable(command) ? (row.ApOpenItemId, row.InvoiceInstallmentId) : (row.InvoiceInstallmentId, row.ApOpenItemId);
            if (wanted is null)
            {
                ContractRules.Add(failures, prefix + needed, $"The {ContractRules.Label(prefix + needed)} field is required.");
            }

            if (unwanted is not null)
            {
                ContractRules.Add(failures, prefix + forbidden, $"The {ContractRules.Label(prefix + forbidden)} field is prohibited.");
            }

            ContractRules.Amount(failures, prefix + "amount", new(row.Amount), Presence.Required, 0m, MaxAmount, minExclusive: true);
        }
    }
}
