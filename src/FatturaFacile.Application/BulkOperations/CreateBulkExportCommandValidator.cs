// <copyright file="CreateBulkExportCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Validates <see cref="CreateBulkExportCommand"/>.</summary>
public sealed class CreateBulkExportCommandValidator : AbstractValidator<CreateBulkExportCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateBulkExportCommandValidator"/> class.</summary>
    public CreateBulkExportCommandValidator()
    {
        _ = RuleFor(c => c.Input.Entity).Must(e => BulkEntityRegistry.Find(e) is not null)
            .WithMessage("The entity is not supported.").OverridePropertyName("entity");
        _ = RuleFor(c => c.Input.Format).Must(f => string.Equals(f, "csv", StringComparison.Ordinal) || string.Equals(f, "xlsx", StringComparison.Ordinal))
            .WithMessage("The format must be csv or xlsx.").OverridePropertyName("format");
        _ = RuleFor(c => c.Input.Delimiter).Must(v => v is null || BulkFileReader.Delimiters.Contains(v, StringComparer.Ordinal))
            .WithMessage("The delimiter is not supported.").OverridePropertyName("delimiter");
        _ = RuleForEach(c => c.Input.Columns).NotEmpty().MaximumLength(100).OverridePropertyName("columns");
        _ = RuleFor(c => c.Input.Search).MaximumLength(200).OverridePropertyName("search");
    }
}
