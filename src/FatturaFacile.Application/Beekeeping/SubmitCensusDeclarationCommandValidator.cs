// <copyright file="SubmitCensusDeclarationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Validates <see cref="SubmitCensusDeclarationCommand"/>.
/// </summary>
public sealed class SubmitCensusDeclarationCommandValidator : AbstractValidator<SubmitCensusDeclarationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SubmitCensusDeclarationCommandValidator"/> class.
    /// </summary>
    public SubmitCensusDeclarationCommandValidator()
    {
        _ = RuleFor(x => x.SubmissionReference).MaximumLength(80).OverridePropertyName("submission_reference");
    }
}
