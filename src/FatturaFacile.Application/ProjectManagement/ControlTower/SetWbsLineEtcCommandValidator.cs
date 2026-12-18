// <copyright file="SetWbsLineEtcCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>Validates <see cref="SetWbsLineEtcCommand"/>.</summary>
public sealed class SetWbsLineEtcCommandValidator : AbstractValidator<SetWbsLineEtcCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SetWbsLineEtcCommandValidator"/> class.</summary>
    public SetWbsLineEtcCommandValidator()
    {
        this.Check((command, failures) =>
        {
            if (!command.ManualEtcOverride.HasValue)
            {
                ContractRules.Add(failures, "manual_etc_override", "The manual etc override field must be present.");
            }

            ContractRules.Amount(failures, "manual_etc_override", command.ManualEtcOverride, Presence.Optional, min: 0m, max: null);
        });
    }
}
