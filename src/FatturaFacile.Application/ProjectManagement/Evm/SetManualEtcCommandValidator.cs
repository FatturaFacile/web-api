// <copyright file="SetManualEtcCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>Validates <see cref="SetManualEtcCommand"/>.</summary>
public sealed class SetManualEtcCommandValidator : AbstractValidator<SetManualEtcCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SetManualEtcCommandValidator"/> class.</summary>
    public SetManualEtcCommandValidator()
    {
        this.Check((command, failures) =>
        {
            if (!command.EstimateToComplete.HasValue)
            {
                ContractRules.Add(failures, "estimate_to_complete", "The estimate to complete field must be present.");
            }

            ContractRules.Amount(failures, "estimate_to_complete", command.EstimateToComplete, Presence.Optional, min: 0m, max: 999_999_999_999m);
            ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, 500);
        });
    }
}
