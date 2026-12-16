// <copyright file="SendNoticeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.DebtCollection;
using FluentValidation;

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>Validates <see cref="SendNoticeCommand"/>.</summary>
public sealed class SendNoticeCommandValidator : AbstractValidator<SendNoticeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SendNoticeCommandValidator"/> class.</summary>
    public SendNoticeCommandValidator()
    {
        this.Check((command, failures) => ContractRules.OneOf(failures, "channel", command.Channel, Presence.Optional, DunningChannels.All));
    }
}
