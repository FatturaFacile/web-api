// <copyright file="GenerateStatutoryCashFlowCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.StatutoryFinancials;
using FluentValidation;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Validates <see cref="GenerateStatutoryCashFlowCommand"/>.</summary>
public sealed class GenerateStatutoryCashFlowCommandValidator : AbstractValidator<GenerateStatutoryCashFlowCommand>
{
    /// <summary>Initializes a new instance of the <see cref="GenerateStatutoryCashFlowCommandValidator"/> class.</summary>
    public GenerateStatutoryCashFlowCommandValidator()
    {
        _ = RuleFor(c => c.Method)
            .Must(v => v is null || StatutoryVocabulary.CashFlowMethods.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("method")
            .WithMessage("The selected method is invalid.");
    }
}
