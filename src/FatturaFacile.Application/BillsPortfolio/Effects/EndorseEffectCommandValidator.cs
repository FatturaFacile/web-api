// <copyright file="EndorseEffectCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>The rules of <see cref="EndorseEffectCommand"/> (Laravel "EndorseEffectRequest").</summary>
public sealed class EndorseEffectCommandValidator : AbstractValidator<EndorseEffectCommand>
{
    private const decimal MaxAmount = 9_999_999_999m;
    private const int MaxAllocations = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="EndorseEffectCommandValidator"/> class.
    /// </summary>
    /// <param name="clock">The clock.</param>
    public EndorseEffectCommandValidator(IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "supplier_id", command.SupplierId, Presence.Required);
            if (command.EndorsedAt.Value is { } date && date > DateOnly.FromDateTime(clock.UtcNow))
            {
                ContractRules.Add(failures, "endorsed_at", "The endorsed at field must be a date before or equal to today.");
            }

            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 2000);
            var rows = command.Allocations.Value ?? [];
            if (rows.Count > MaxAllocations)
            {
                ContractRules.Add(failures, "allocations", "The allocations field must not have more than 100 items.");
            }

            for (var index = 0; index < rows.Count; index++)
            {
                var prefix = "allocations." + index.ToString(CultureInfo.InvariantCulture) + ".";
                if (rows[index].ApOpenItemId is null)
                {
                    ContractRules.Add(failures, prefix + "ap_open_item_id", "The ap open item id field is required.");
                }

                ContractRules.Amount(failures, prefix + "amount", new(rows[index].Amount), Presence.Required, 0m, MaxAmount, minExclusive: true);
            }
        });
    }
}
