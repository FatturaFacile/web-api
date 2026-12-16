// <copyright file="IssueMessaInMoraCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.DebtCollection;
using FluentValidation;

namespace FatturaFacile.Application.DebtCollection.MessaInMora;

/// <summary>Validates <see cref="IssueMessaInMoraCommand"/>.</summary>
public sealed class IssueMessaInMoraCommandValidator : AbstractValidator<IssueMessaInMoraCommand>
{
    /// <summary>Initializes a new instance of the <see cref="IssueMessaInMoraCommandValidator"/> class.</summary>
    public IssueMessaInMoraCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "customer_id", command.CustomerId, Presence.Required);
            if (DebtFilterRules.Listed(failures, "receivable_item_ids", command.ReceivableItemIds) && command.ReceivableItemIds.Value!.Count == 0)
            {
                ContractRules.Add(failures, "receivable_item_ids", "The receivable item ids field must have at least 1 items.");
            }

            ClmValidation.Uuids(failures, "receivable_item_ids", command.ReceivableItemIds);
            ContractRules.OneOf(failures, "locale", command.Locale, Presence.Optional, DunningTemplateCodes.Locales);
        });
    }
}
