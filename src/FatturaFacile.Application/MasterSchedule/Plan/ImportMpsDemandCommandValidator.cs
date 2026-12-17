// <copyright file="ImportMpsDemandCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MasterSchedule;
using FluentValidation;

namespace FatturaFacile.Application.MasterSchedule.Plan;

/// <summary>Validates <see cref="ImportMpsDemandCommand"/>.</summary>
public sealed class ImportMpsDemandCommandValidator : AbstractValidator<ImportMpsDemandCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ImportMpsDemandCommandValidator"/> class.</summary>
    public ImportMpsDemandCommandValidator()
    {
        _ = RuleFor(c => c.Source).Must(s => s is null || MpsVocabulary.Sources.Contains(s, StringComparer.Ordinal))
            .OverridePropertyName("source").WithMessage("The selected source is invalid.");
    }
}
