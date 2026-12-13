// <copyright file="GenerateSddPreNotificationsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>The rules of a notice run.</summary>
public sealed class GenerateSddPreNotificationsCommandValidator : AbstractValidator<GenerateSddPreNotificationsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="GenerateSddPreNotificationsCommandValidator"/> class.</summary>
    /// <param name="time">The clock.</param>
    public GenerateSddPreNotificationsCommandValidator(TimeProvider time)
    {
        ArgumentNullException.ThrowIfNull(time);
        this.Check((command, failures) =>
        {
            if (ContractRules.Filled(failures, "collection_date", command.CollectionDate, Presence.Required)
                && command.CollectionDate.Value <= DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime))
            {
                ContractRules.Add(failures, "collection_date", "The collection date field must be a date after today.");
            }

            ContractRules.OneOf(failures, "scheme", command.Scheme, Presence.Required, SddSchemes.All);
            ContractRules.OneOf(failures, "channel", command.Channel, Presence.Optional, SddNoticeChannels.All);
        });
    }
}
