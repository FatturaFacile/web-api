// <copyright file="RunLeaveAccrualsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Validates <see cref="RunLeaveAccrualsCommand"/>.</summary>
public sealed class RunLeaveAccrualsCommandValidator : AbstractValidator<RunLeaveAccrualsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RunLeaveAccrualsCommandValidator"/> class.</summary>
    public RunLeaveAccrualsCommandValidator()
    {
        this.Check<RunLeaveAccrualsCommand>((command, failures) =>
        {
            if (command.FiscalYear.Or(fallback: null) is < 2000 or > 2100)
            {
                ContractRules.Add(failures, "fiscal_year", "The fiscal year field must be between 2000 and 2100.");
            }
        });
    }
}
