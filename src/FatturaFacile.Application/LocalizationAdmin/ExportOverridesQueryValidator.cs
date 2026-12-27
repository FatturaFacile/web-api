// <copyright file="ExportOverridesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Validates <see cref="ExportOverridesQuery"/>.</summary>
public sealed class ExportOverridesQueryValidator : AbstractValidator<ExportOverridesQuery>
{
    private static readonly string[] Formats = ["json", "csv", "xliff"];
    private static readonly string[] Scopes = ["overrides", "all"];
    private static readonly string[] Versions = ["1.2", "2.0"];

    /// <summary>
    /// Initializes a new instance of the <see cref="ExportOverridesQueryValidator"/> class.
    /// </summary>
    public ExportOverridesQueryValidator()
    {
        _ = RuleFor(q => q.Format).Must(f => f is not null && Formats.Contains(f, StringComparer.Ordinal)).WithMessage("The format is json, csv or xliff.");
        _ = RuleFor(q => q.Locale).Must(l => string.IsNullOrEmpty(l) || CustomizerLocales.Find(l) is not null).WithMessage("The locale is not supported.");
        _ = RuleFor(q => q.Locale).NotEmpty().When(q => string.Equals(q.Format, "xliff", StringComparison.Ordinal) && string.Equals(q.XliffVersion, "2.0", StringComparison.Ordinal));
        _ = RuleFor(q => q.Module).MaximumLength(60);
        _ = RuleFor(q => q.Scope).Must(s => s is null || Scopes.Contains(s, StringComparer.Ordinal)).WithMessage("The scope is overrides or all.");
        _ = RuleFor(q => q.XliffVersion).Must(v => v is null || Versions.Contains(v, StringComparer.Ordinal)).WithMessage("The XLIFF version is 1.2 or 2.0.");
    }
}
