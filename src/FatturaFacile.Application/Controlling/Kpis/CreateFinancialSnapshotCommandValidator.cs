// <copyright file="CreateFinancialSnapshotCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Controlling.Kpis;

/// <summary>Validates <see cref="CreateFinancialSnapshotCommand"/>.</summary>
public sealed class CreateFinancialSnapshotCommandValidator : AbstractValidator<CreateFinancialSnapshotCommand>
{
    private const decimal Limit = 99_999_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="CreateFinancialSnapshotCommandValidator"/> class.</summary>
    public CreateFinancialSnapshotCommandValidator()
    {
        this.Check((command, failures) =>
        {
            if (command.SnapshotDate.Value is null)
            {
                ContractRules.Add(failures, "snapshot_date", "The snapshot date field is required.");
            }

            ContractRules.OneOf(failures, "mode", command.Mode, Presence.Optional, ControllingContract.SnapshotModes);
            var manual = string.Equals(command.Mode.Value, "manual", StringComparison.Ordinal) ? Presence.Required : Presence.Optional;
            void Number(string field, Optional<decimal?> value, Presence presence) => ContractRules.Amount(failures, field, value, presence, -Limit, Limit);
            Number("accounts_receivable_balance", command.AccountsReceivableBalance, manual);
            Number("overdue_receivables_balance", command.OverdueReceivablesBalance, Presence.Optional);
            Number("accounts_payable_balance", command.AccountsPayableBalance, manual);
            Number("inventory_valuation_balance", command.InventoryValuationBalance, manual);
            Number("cash_and_bank_balance", command.CashAndBankBalance, Presence.Optional);
            Number("credit_sales_period", command.CreditSalesPeriod, Presence.Optional);
            Number("credit_purchases_period", command.CreditPurchasesPeriod, Presence.Optional);
            Number("cogs_period", command.CogsPeriod, Presence.Optional);
        });
    }
}
