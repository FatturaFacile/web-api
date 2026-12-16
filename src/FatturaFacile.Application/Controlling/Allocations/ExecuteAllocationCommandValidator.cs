// <copyright file="ExecuteAllocationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>Validates <see cref="ExecuteAllocationCommand"/>.</summary>
public sealed class ExecuteAllocationCommandValidator : AbstractValidator<ExecuteAllocationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ExecuteAllocationCommandValidator"/> class.</summary>
    public ExecuteAllocationCommandValidator()
    {
        this.Check((command, failures) => AllocationPeriodRules.Check(failures, command.FiscalYear, command.FiscalMonth));
    }
}
