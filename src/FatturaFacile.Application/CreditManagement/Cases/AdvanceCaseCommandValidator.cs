// <copyright file="AdvanceCaseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>Validates <see cref="AdvanceCaseCommand"/> (Laravel "AdvanceCaseRequest").</summary>
public sealed class AdvanceCaseCommandValidator : AbstractValidator<AdvanceCaseCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AdvanceCaseCommandValidator"/> class.</summary>
    public AdvanceCaseCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "outcome", command.Outcome, Presence.Optional, 2000));
    }
}
