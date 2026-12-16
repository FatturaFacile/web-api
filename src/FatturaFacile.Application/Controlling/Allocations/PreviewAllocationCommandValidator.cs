// <copyright file="PreviewAllocationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>Validates <see cref="PreviewAllocationCommand"/>.</summary>
public sealed class PreviewAllocationCommandValidator : AbstractValidator<PreviewAllocationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewAllocationCommandValidator"/> class.</summary>
    public PreviewAllocationCommandValidator()
    {
        this.Check((command, failures) => AllocationPeriodRules.Check(failures, command.FiscalYear, command.FiscalMonth));
    }
}
