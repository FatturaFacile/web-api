// <copyright file="SavePrintTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Validates <see cref="SavePrintTemplateCommand"/>.</summary>
public sealed class SavePrintTemplateCommandValidator : AbstractValidator<SavePrintTemplateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SavePrintTemplateCommandValidator"/> class.</summary>
    public SavePrintTemplateCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) => PrintTemplateInputRules.Check(command.Input, context));
    }
}
