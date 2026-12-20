// <copyright file="RollbackPrintTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Validates <see cref="RollbackPrintTemplateCommand"/>.</summary>
public sealed class RollbackPrintTemplateCommandValidator : AbstractValidator<RollbackPrintTemplateCommand>
{
    private const int MaxSummary = 255;

    /// <summary>Initializes a new instance of the <see cref="RollbackPrintTemplateCommandValidator"/> class.</summary>
    public RollbackPrintTemplateCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.ChangeSummary is { Length: > MaxSummary })
            {
                context.AddFailure("change_summary", "The change summary field must not be greater than 255 characters.");
            }
        });
    }
}
