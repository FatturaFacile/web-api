// <copyright file="SaveResourceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Resources;

/// <summary>Validates <see cref="SaveResourceCommand"/>.</summary>
public sealed class SaveResourceCommandValidator : AbstractValidator<SaveResourceCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveResourceCommandValidator"/> class.</summary>
    public SaveResourceCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "name", command.Name, Presence.Optional, 150);
            ContractRules.Amount(failures, "internal_hourly_cost", command.InternalHourlyCost, Presence.Required, 0m, 99_999m);
            ContractRules.Amount(failures, "billing_hourly_rate", command.BillingHourlyRate, Presence.Required, 0m, 99_999m);
            ContractRules.Amount(failures, "weekly_capacity_hours", command.WeeklyCapacityHours, Presence.Optional, 0m, 168m);
        });
    }
}
