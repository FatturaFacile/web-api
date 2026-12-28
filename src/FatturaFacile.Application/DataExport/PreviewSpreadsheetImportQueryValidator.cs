// <copyright file="PreviewSpreadsheetImportQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DataExport;

/// <summary>Checks a preview request.</summary>
public sealed class PreviewSpreadsheetImportQueryValidator : AbstractValidator<PreviewSpreadsheetImportQuery>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewSpreadsheetImportQueryValidator"/> class.</summary>
    public PreviewSpreadsheetImportQueryValidator()
    {
        _ = RuleFor(q => q.Dataset).Must(v => v is not null && SpreadsheetImport.Datasets.Contains(v, StringComparer.Ordinal))
            .WithMessage("The dataset is not supported.").OverridePropertyName("dataset");
        _ = RuleFor(q => q.Content).Must(c => c.Length is > 0 and <= SpreadsheetImport.MaxBytes)
            .WithMessage("A file of at most 10 MB is required.").OverridePropertyName("file");
        _ = RuleFor(q => q.FileName).Must(SpreadsheetImport.IsSupported).When(q => !q.Content.IsEmpty)
            .WithMessage("The file must be csv, txt or xlsx.").OverridePropertyName("file");
        _ = RuleFor(q => q.HasMapping).Equal(toCompare: false).WithMessage("The preview takes no mapping.").OverridePropertyName("mapping");
    }
}
