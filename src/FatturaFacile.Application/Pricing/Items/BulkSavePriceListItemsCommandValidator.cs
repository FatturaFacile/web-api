// <copyright file="BulkSavePriceListItemsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Pricing.Items;

/// <summary>
/// Validates <see cref="BulkSavePriceListItemsCommand"/> (Laravel "BulkPriceListItemsRequest").
/// </summary>
public sealed class BulkSavePriceListItemsCommandValidator : AbstractValidator<BulkSavePriceListItemsCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BulkSavePriceListItemsCommandValidator"/> class.
    /// </summary>
    /// <param name="rules">The item rules.</param>
    public BulkSavePriceListItemsCommandValidator(PriceListItemRules rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        _ = RuleFor(c => c).CustomAsync(async (command, context, cancellationToken) =>
        {
            var failures = new List<ValidationFailure>();
            ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, PricingRules.ReasonMaxLength);
            await CheckItemsAsync(failures, command, rules, cancellationToken).ConfigureAwait(false);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    private static async Task CheckItemsAsync(List<ValidationFailure> failures, BulkSavePriceListItemsCommand command, PriceListItemRules rules, CancellationToken cancellationToken)
    {
        if (command.Items.Value is null)
        {
            ContractRules.Add(failures, "items", "The items field is required.");
            return;
        }

        var rows = command.Items.Value;
        if (rows.Count == 0)
        {
            ContractRules.Add(failures, "items", "The items field must have at least 1 items.");
        }
        else if (rows.Count > BulkSavePriceListItemsCommand.MaxRows)
        {
            ContractRules.Add(failures, "items", "The items field must not have more than 1000 items.");
        }

        for (var index = 0; index < rows.Count; index++)
        {
            var prefix = "items." + index.ToString(CultureInfo.InvariantCulture) + ".";
            await rules.CheckAsync(failures, prefix, rows[index], Presence.Required, standalone: false, cancellationToken).ConfigureAwait(false);
        }
    }
}
