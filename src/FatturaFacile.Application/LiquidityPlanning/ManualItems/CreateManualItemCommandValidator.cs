// <copyright file="CreateManualItemCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.LiquidityPlanning.ManualItems;

/// <summary>Validates <see cref="CreateManualItemCommand"/>.</summary>
public sealed class CreateManualItemCommandValidator : AbstractValidator<CreateManualItemCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateManualItemCommandValidator"/> class.</summary>
    public CreateManualItemCommandValidator()
    {
        this.Check((command, failures) => ManualItemRules.Check(failures, command));
    }
}
