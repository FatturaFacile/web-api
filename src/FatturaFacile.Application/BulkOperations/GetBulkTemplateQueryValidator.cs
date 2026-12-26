// <copyright file="GetBulkTemplateQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Validates <see cref="GetBulkTemplateQuery"/>.</summary>
public sealed class GetBulkTemplateQueryValidator : AbstractValidator<GetBulkTemplateQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetBulkTemplateQueryValidator"/> class.</summary>
    public GetBulkTemplateQueryValidator()
    {
        _ = RuleFor(q => q.Format).Must(f => f is null || string.Equals(f, "csv", StringComparison.Ordinal) || string.Equals(f, "xlsx", StringComparison.Ordinal)).WithMessage("The format must be csv or xlsx.").OverridePropertyName("format");
        _ = RuleFor(q => q.Delimiter).Must(v => v is null || BulkFileReader.Delimiters.Contains(v, StringComparer.Ordinal))
            .WithMessage("The delimiter is not supported.").OverridePropertyName("delimiter");
        _ = RuleFor(q => q.Locale).MaximumLength(10).OverridePropertyName("locale");
    }
}
