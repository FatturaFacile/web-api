// <copyright file="ValidatePrintTemplateQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Validates <see cref="ValidatePrintTemplateQuery"/>.</summary>
public sealed class ValidatePrintTemplateQueryValidator : AbstractValidator<ValidatePrintTemplateQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ValidatePrintTemplateQueryValidator"/> class.</summary>
    public ValidatePrintTemplateQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) => PrintTemplateInputRules.Check(query.Input, context));
    }
}
