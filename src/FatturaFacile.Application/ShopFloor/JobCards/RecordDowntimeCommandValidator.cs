// <copyright file="RecordDowntimeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ShopFloor.JobCards;

/// <summary>Validates <see cref="RecordDowntimeCommand"/>.</summary>
public sealed class RecordDowntimeCommandValidator : AbstractValidator<RecordDowntimeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordDowntimeCommandValidator"/> class.</summary>
    public RecordDowntimeCommandValidator()
    {
        this.Check<RecordDowntimeCommand>((command, failures) =>
        {
            ContractRules.Amount(failures, "downtime_minutes", command.DowntimeMinutes, Presence.Required, 0m, 100_000m, minExclusive: true);
            ContractRules.Text(failures, "reason", command.Reason, Presence.Required, 255);
        });
    }
}
