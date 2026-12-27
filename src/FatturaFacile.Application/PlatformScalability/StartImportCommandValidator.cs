// <copyright file="StartImportCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Validates an import request.</summary>
public sealed class StartImportCommandValidator : AbstractValidator<StartImportCommand>
{
    /// <summary>The largest file in bytes.</summary>
    public const int MaxBytes = 10 * 1024 * 1024;

    /// <summary>Initializes a new instance of the <see cref="StartImportCommandValidator"/> class.</summary>
    public StartImportCommandValidator()
    {
        _ = RuleFor(c => c.Target).Must(v => BackgroundTaskTypes.ImportTargets.Contains(v, StringComparer.Ordinal)).WithMessage("The target is not supported.");
        _ = RuleFor(c => c.FileName)
            .Must(v => new[] { ".csv", ".txt" }.Contains(Path.GetExtension(v ?? string.Empty), StringComparer.OrdinalIgnoreCase)).WithMessage("The file must be a CSV or TXT file.")
            .MaximumLength(255);
        _ = RuleFor(c => c.Content).Must(c => c.Length is > 0 and <= MaxBytes).WithMessage("The file is required and at most 10 MB.");
    }
}
