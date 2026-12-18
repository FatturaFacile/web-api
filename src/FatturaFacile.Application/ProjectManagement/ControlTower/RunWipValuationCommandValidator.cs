// <copyright file="RunWipValuationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>Validates <see cref="RunWipValuationCommand"/>.</summary>
public sealed class RunWipValuationCommandValidator : AbstractValidator<RunWipValuationCommand>
{
    private static readonly string[] Countries = ["CH", "IT"];

    /// <summary>Initializes a new instance of the <see cref="RunWipValuationCommandValidator"/> class.</summary>
    public RunWipValuationCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "country_code", command.CountryCode, Presence.Required, Countries);
            _ = ContractRules.Filled(failures, "as_of_date", command.AsOfDate, Presence.Required);
            ContractRules.Amount(failures, "pv_bcws", command.PvBcws, Presence.Required, min: 0m, max: null);
            ContractRules.Amount(failures, "ev_bcwp", command.EvBcwp, Presence.Required, min: 0m, max: null);
            ContractRules.Amount(failures, "billed_to_date", command.BilledToDate, Presence.Optional, min: 0m, max: null);
        });
    }
}
