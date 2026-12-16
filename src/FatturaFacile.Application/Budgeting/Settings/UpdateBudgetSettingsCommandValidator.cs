// <copyright file="UpdateBudgetSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.Settings;

/// <summary>Validates the settings.</summary>
public sealed class UpdateBudgetSettingsCommandValidator : AbstractValidator<UpdateBudgetSettingsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateBudgetSettingsCommandValidator"/> class.</summary>
    public UpdateBudgetSettingsCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Amount(failures, "amber_threshold_percent", command.AmberThresholdPercent, Presence.RequiredWhenSent, 0m, 1000m);
            ContractRules.Amount(failures, "red_threshold_percent", command.RedThresholdPercent, Presence.RequiredWhenSent, 0m, 1000m);
            ClmValidation.Whole(failures, "override_validity_days", command.OverrideValidityDays, Presence.RequiredWhenSent, 1, 366);
        });
    }
}
