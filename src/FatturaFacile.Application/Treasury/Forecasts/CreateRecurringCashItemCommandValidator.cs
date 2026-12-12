// <copyright file="CreateRecurringCashItemCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// Validates <see cref="CreateRecurringCashItemCommand"/>, worded like the Laravel "StoreRecurringCashItemRequest".
/// </summary>
public sealed class CreateRecurringCashItemCommandValidator : AbstractValidator<CreateRecurringCashItemCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateRecurringCashItemCommandValidator"/> class.
    /// </summary>
    public CreateRecurringCashItemCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "name", command.Name, Presence.Required, RecurringCashItem.NameMaxLength);
            ContractRules.Text(failures, "category", command.Category, Presence.RequiredWhenSent, RecurringCashItem.CategoryMaxLength);
            ContractRules.OneOf(failures, "direction", command.Direction, Presence.Required, ForecastFlowTypes.All);
            TreasuryRules.MovementAmount(failures, "amount", command.Amount);
            TreasuryRules.CurrencyCode(failures, "currency", command.Currency);
            ContractRules.OneOf(failures, "frequency", command.Frequency, Presence.Required, RecurringFrequencies.All);
            _ = ContractRules.Filled(failures, "next_date", command.NextDate, Presence.Required);
            if (command.NextDate.Value is { } next && command.EndDate.Value is { } end && end < next)
            {
                ContractRules.Add(failures, "end_date", "The end date field must be a date after or equal to next date.");
            }
        });
    }
}
