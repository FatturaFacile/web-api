// <copyright file="StartExportCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Validates an export request.</summary>
public sealed class StartExportCommandValidator : AbstractValidator<StartExportCommand>
{
    /// <summary>Initializes a new instance of the <see cref="StartExportCommandValidator"/> class.</summary>
    public StartExportCommandValidator()
    {
        _ = RuleFor(c => c.Resource).Must(v => PlatformDataSources.Keys.Contains(v, StringComparer.Ordinal)).WithMessage("The dataset is not supported.");
        _ = RuleFor(c => c.Format).Must(v => PlatformRowWriter.Formats.Contains(v, StringComparer.Ordinal)).WithMessage("The format is not supported.");
        _ = RuleFor(c => c.Filter).SetValidator(new DataFilterValidator());
    }
}
