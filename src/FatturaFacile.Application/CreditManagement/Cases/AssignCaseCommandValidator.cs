// <copyright file="AssignCaseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>Validates <see cref="AssignCaseCommand"/> (Laravel "AssignCaseRequest").</summary>
public sealed class AssignCaseCommandValidator : AbstractValidator<AssignCaseCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AssignCaseCommandValidator"/> class.</summary>
    public AssignCaseCommandValidator()
    {
        this.Check((command, failures) =>
        {
            if (!command.CollectorId.HasValue)
            {
                ContractRules.Add(failures, "collector_id", "The collector id field must be present.");
            }
        });
    }
}
