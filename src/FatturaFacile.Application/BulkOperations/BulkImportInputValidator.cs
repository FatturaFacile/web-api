// <copyright file="BulkImportInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Validates the options of a preview or start.</summary>
public sealed class BulkImportInputValidator : AbstractValidator<BulkImportInput>
{
    /// <summary>Initializes a new instance of the <see cref="BulkImportInputValidator"/> class.</summary>
    public BulkImportInputValidator()
    {
        _ = RuleForEach(i => i.Mapping).Must(p => p.Value is null || p.Value.Length <= 100).WithMessage("A field name has at most 100 characters.").OverridePropertyName("mapping");
        _ = RuleFor(i => i.DedupeKey).MaximumLength(60).OverridePropertyName("dedupe_key");
        _ = RuleFor(i => i.DedupeStrategy).Must(v => v is null || BulkValueNames.DedupeStrategies.Contains(v, StringComparer.Ordinal))
            .WithMessage("The duplicate strategy is not supported.").OverridePropertyName("dedupe_strategy");
        _ = RuleFor(i => i.UpdateMode).Must(v => v is null || BulkValueNames.UpdateModes.Contains(v, StringComparer.Ordinal))
            .WithMessage("The update mode is not supported.").OverridePropertyName("update_mode");
        _ = RuleForEach(i => i.Normalizations).Must(BulkQualityCatalog.Normalizers.ContainsKey)
            .WithMessage("The normalization is not supported.").OverridePropertyName("normalizations");
        _ = RuleFor(i => i.Delimiter).Must(v => v is null || BulkFileReader.Delimiters.Contains(v, StringComparer.Ordinal))
            .WithMessage("The delimiter is not supported.").OverridePropertyName("delimiter");
        _ = RuleFor(i => i.Encoding).Must(v => v is null || BulkFileReader.Encodings.Contains(v, StringComparer.Ordinal))
            .WithMessage("The encoding is not supported.").OverridePropertyName("encoding");
        _ = RuleFor(i => i.SampleSize).InclusiveBetween(1, 100).OverridePropertyName("sample_size");
    }
}
