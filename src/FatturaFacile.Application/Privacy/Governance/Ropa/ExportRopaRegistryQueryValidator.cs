// <copyright file="ExportRopaRegistryQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Privacy.Governance.Ropa;

/// <summary>
/// Validates <see cref="ExportRopaRegistryQuery"/> with the inline rule of Laravel "RopaController::export".
/// </summary>
public sealed class ExportRopaRegistryQueryValidator : AbstractValidator<ExportRopaRegistryQuery>
{
    /// <summary>
    /// The default export format.
    /// </summary>
    public const string DefaultFormat = "pdf";

    /// <summary>
    /// Initializes a new instance of the <see cref="ExportRopaRegistryQueryValidator"/> class.
    /// </summary>
    public ExportRopaRegistryQueryValidator()
    {
        _ = RuleFor(q => q.Format)
            .Must(format => string.Equals(format, DefaultFormat, StringComparison.Ordinal) || string.Equals(format, "xlsx", StringComparison.Ordinal))
            .WithMessage("The selected format is invalid.")
            .OverridePropertyName("format")
            .When(q => !string.IsNullOrWhiteSpace(q.Format));
    }
}
