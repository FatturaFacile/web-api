// <copyright file="DecideBudgetOverrideCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Validates <see cref="DecideBudgetOverrideCommand"/>.</summary>
public sealed class DecideBudgetOverrideCommandValidator : AbstractValidator<DecideBudgetOverrideCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DecideBudgetOverrideCommandValidator"/> class.</summary>
    public DecideBudgetOverrideCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "comment", command.Comment, Presence.Optional, 1000);
            ContractRules.Amount(failures, "approved_amount", command.ApprovedAmount, Presence.Optional, 0.01m, 9_999_999_999_999m);
        });
    }
}
