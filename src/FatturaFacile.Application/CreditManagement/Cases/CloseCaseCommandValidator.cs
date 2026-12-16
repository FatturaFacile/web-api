// <copyright file="CloseCaseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.CreditManagement;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>Validates <see cref="CloseCaseCommand"/> (Laravel "CloseCaseRequest").</summary>
public sealed class CloseCaseCommandValidator : AbstractValidator<CloseCaseCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CloseCaseCommandValidator"/> class.</summary>
    public CloseCaseCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "outcome", command.Outcome, Presence.Required, CreditCaseStatuses.Closed);
            ContractRules.Text(failures, "note", command.Note, Presence.Optional, 2000);
        });
    }
}
