// <copyright file="CreateRevenueRecognitionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Recognition;

/// <summary>Validates <see cref="CreateRevenueRecognitionCommand"/>.</summary>
public sealed class CreateRevenueRecognitionCommandValidator : AbstractValidator<CreateRevenueRecognitionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateRevenueRecognitionCommandValidator"/> class.</summary>
    public CreateRevenueRecognitionCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "accounting_period_date", command.AccountingPeriodDate, Presence.Required);
            ContractRules.Amount(failures, "override_completion_percentage", command.OverrideCompletionPercentage, Presence.Optional, 0m, 100m);
        });
    }
}
