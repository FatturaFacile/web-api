// <copyright file="UpdateManualItemCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.LiquidityPlanning.ManualItems;

/// <summary>Validates <see cref="UpdateManualItemCommand"/>.</summary>
public sealed class UpdateManualItemCommandValidator : AbstractValidator<UpdateManualItemCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateManualItemCommandValidator"/> class.</summary>
    public UpdateManualItemCommandValidator()
    {
        this.Check((command, failures) => ManualItemRules.Check(failures, command));
    }
}
