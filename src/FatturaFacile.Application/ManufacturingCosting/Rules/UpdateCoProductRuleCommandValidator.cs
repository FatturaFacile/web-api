// <copyright file="UpdateCoProductRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ManufacturingCosting.Rules;

/// <summary>Validates <see cref="UpdateCoProductRuleCommand"/>.</summary>
public sealed class UpdateCoProductRuleCommandValidator : AbstractValidator<UpdateCoProductRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateCoProductRuleCommandValidator"/> class.</summary>
    public UpdateCoProductRuleCommandValidator()
    {
        this.Check((command, failures) => CoProductRuleRules.Check(failures, command));
    }
}
