// <copyright file="UpdateAllocationDriverCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.IndustrialCosting.Drivers;

/// <summary>Validates <see cref="UpdateAllocationDriverCommand"/>.</summary>
public sealed class UpdateAllocationDriverCommandValidator : AbstractValidator<UpdateAllocationDriverCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateAllocationDriverCommandValidator"/> class.</summary>
    public UpdateAllocationDriverCommandValidator()
    {
        this.Check((command, failures) => AllocationDriverRules.Check(failures, command, creating: false));
    }
}
