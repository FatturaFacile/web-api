// <copyright file="GenerateNoticesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.DebtCollection;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.DebtCollection.Proposals;

/// <summary>Validates <see cref="GenerateNoticesCommand"/>.</summary>
public sealed class GenerateNoticesCommandValidator : AbstractValidator<GenerateNoticesCommand>
{
    private const int MaxGroups = 500;

    /// <summary>Initializes a new instance of the <see cref="GenerateNoticesCommandValidator"/> class.</summary>
    public GenerateNoticesCommandValidator()
    {
        this.Check((command, failures) =>
        {
            CheckGroups(failures, command.Groups);
            ContractRules.OneOf(failures, "channel", command.Channel, Presence.Required, DunningChannels.All);
            ContractRules.OneOf(failures, "locale", command.Locale, Presence.Optional, DunningTemplateCodes.Locales);
        });
    }

    private static void CheckGroups(ICollection<ValidationFailure> failures, Optional<IReadOnlyList<NoticeGroupFields>?> groups)
    {
        if (!DebtFilterRules.Listed(failures, "groups", groups))
        {
            return;
        }

        var list = groups.Value!;
        if (list.Count == 0)
        {
            ContractRules.Add(failures, "groups", "The groups field must have at least 1 items.");
        }
        else if (list.Count > MaxGroups)
        {
            ContractRules.Add(failures, "groups", "The groups field must not have more than 500 items.");
        }

        for (var index = 0; index < list.Count; index++)
        {
            var prefix = "groups." + index.ToString(CultureInfo.InvariantCulture) + ".";
            var group = list[index];
            _ = ContractRules.Filled(failures, prefix + "customer_id", group.CustomerId, Presence.Required);
            ClmValidation.ExactLength(failures, prefix + "currency", group.Currency, Presence.Required, 3);
            ClmValidation.Whole(failures, prefix + "level", group.Level, Presence.Required, 0, 3);
            if (DebtFilterRules.Listed(failures, prefix + "receivable_item_ids", group.ReceivableItemIds))
            {
                if (group.ReceivableItemIds.Value!.Count == 0)
                {
                    ContractRules.Add(failures, prefix + "receivable_item_ids", $"The {ContractRules.Label(prefix + "receivable_item_ids")} field must have at least 1 items.");
                }

                ClmValidation.Uuids(failures, prefix + "receivable_item_ids", group.ReceivableItemIds);
            }
        }
    }
}
