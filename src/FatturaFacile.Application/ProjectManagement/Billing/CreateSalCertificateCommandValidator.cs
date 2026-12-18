// <copyright file="CreateSalCertificateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Validates <see cref="CreateSalCertificateCommand"/>.</summary>
public sealed class CreateSalCertificateCommandValidator : AbstractValidator<CreateSalCertificateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateSalCertificateCommandValidator"/> class.</summary>
    public CreateSalCertificateCommandValidator()
    {
        this.Check((command, failures) =>
        {
            var hasStart = ContractRules.Filled(failures, "period_start_date", command.PeriodStartDate, Presence.Required);
            var hasEnd = ContractRules.Filled(failures, "period_end_date", command.PeriodEndDate, Presence.Required);
            if (hasStart && hasEnd && command.PeriodEndDate.Value!.Value < command.PeriodStartDate.Value!.Value)
            {
                ContractRules.Add(failures, "period_end_date", "The period end date field must be a date after or equal to period start date.");
            }

            ContractRules.Amount(failures, "cumulative_completion_percent", command.CumulativeCompletionPercent, Presence.Required, 0m, 100m, minExclusive: true);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 500);
        });
    }
}
