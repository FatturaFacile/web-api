// <copyright file="ImportSpreadsheetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DataExport;

/// <summary>Checks an import request.</summary>
public sealed class ImportSpreadsheetCommandValidator : AbstractValidator<ImportSpreadsheetCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ImportSpreadsheetCommandValidator"/> class.</summary>
    public ImportSpreadsheetCommandValidator()
    {
        _ = RuleFor(c => c.Dataset).Must(v => v is not null && SpreadsheetImport.Datasets.Contains(v, StringComparer.Ordinal))
            .WithMessage("The dataset is not supported.").OverridePropertyName("dataset");
        _ = RuleFor(c => c.Content).Must(c => c.Length is > 0 and <= SpreadsheetImport.MaxBytes)
            .WithMessage("A file of at most 10 MB is required.").OverridePropertyName("file");
        _ = RuleFor(c => c.FileName).Must(SpreadsheetImport.IsSupported).When(c => !c.Content.IsEmpty)
            .WithMessage("The file must be csv, txt or xlsx.").OverridePropertyName("file");
        _ = RuleFor(c => c.Mapping)
            .Must(m => m.Count > 0 && m.All(p => !string.IsNullOrWhiteSpace(p.Value) && p.Value.Length <= 255))
            .WithMessage("A column mapping is required.").OverridePropertyName("mapping");
    }
}
