// <copyright file="RunWipRecognitionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.ProjectManagement;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Wip;

/// <summary>Validates <see cref="RunWipRecognitionCommand"/>.</summary>
public sealed class RunWipRecognitionCommandValidator : AbstractValidator<RunWipRecognitionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RunWipRecognitionCommandValidator"/> class.</summary>
    public RunWipRecognitionCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "period_end_date", command.PeriodEndDate, Presence.Required);
            ContractRules.OneOf(failures, "valuation_method", command.ValuationMethod, Presence.Optional, PrjBillingVocabulary.WipMethods);
        });
    }
}
