// <copyright file="SendSddPreNotificationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>The rules of a single notice.</summary>
public sealed class SendSddPreNotificationCommandValidator : AbstractValidator<SendSddPreNotificationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SendSddPreNotificationCommandValidator"/> class.</summary>
    /// <param name="time">The clock.</param>
    public SendSddPreNotificationCommandValidator(TimeProvider time)
    {
        ArgumentNullException.ThrowIfNull(time);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "receivable_item_id", command.ReceivableItemId, Presence.Required);
            if (ContractRules.Filled(failures, "collection_date", command.CollectionDate, Presence.Required)
                && command.CollectionDate.Value <= DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime))
            {
                ContractRules.Add(failures, "collection_date", "The collection date field must be a date after today.");
            }

            ContractRules.OneOf(failures, "channel", command.Channel, Presence.Optional, SddNoticeChannels.All);
        });
    }
}
