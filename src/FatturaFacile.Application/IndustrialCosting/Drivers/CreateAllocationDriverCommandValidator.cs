// <copyright file="CreateAllocationDriverCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.IndustrialCosting.Drivers;

/// <summary>Validates <see cref="CreateAllocationDriverCommand"/>.</summary>
public sealed class CreateAllocationDriverCommandValidator : AbstractValidator<CreateAllocationDriverCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateAllocationDriverCommandValidator"/> class.</summary>
    public CreateAllocationDriverCommandValidator()
    {
        this.Check((command, failures) => AllocationDriverRules.Check(failures, command, creating: true));
    }
}
