// <copyright file="SavePriceListItemCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Pricing.Items;

/// <summary>
/// Validates <see cref="SavePriceListItemCommand"/> (Laravel "PriceListItemRequest": a PUT validates only the fields it sends).
/// </summary>
public sealed class SavePriceListItemCommandValidator : AbstractValidator<SavePriceListItemCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SavePriceListItemCommandValidator"/> class.
    /// </summary>
    /// <param name="rules">The item rules.</param>
    public SavePriceListItemCommandValidator(PriceListItemRules rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        _ = RuleFor(c => c).CustomAsync(async (command, context, cancellationToken) =>
        {
            var failures = new List<ValidationFailure>();
            var presence = command.Id is null ? Presence.Required : Presence.RequiredWhenSent;
            await rules.CheckAsync(failures, string.Empty, command.Fields, presence, standalone: true, cancellationToken).ConfigureAwait(false);
            ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, PricingRules.ReasonMaxLength);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
