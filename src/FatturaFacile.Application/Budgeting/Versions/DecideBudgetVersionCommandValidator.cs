// <copyright file="DecideBudgetVersionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.Versions;

/// <summary>Validates <see cref="DecideBudgetVersionCommand"/>.</summary>
public sealed class DecideBudgetVersionCommandValidator : AbstractValidator<DecideBudgetVersionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DecideBudgetVersionCommandValidator"/> class.</summary>
    public DecideBudgetVersionCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "comment", command.Comment, Presence.Optional, 1000));
    }
}
