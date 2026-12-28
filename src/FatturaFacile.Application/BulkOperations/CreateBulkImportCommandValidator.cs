// <copyright file="CreateBulkImportCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Validates <see cref="CreateBulkImportCommand"/>.</summary>
public sealed class CreateBulkImportCommandValidator : AbstractValidator<CreateBulkImportCommand>
{
    /// <summary>The largest accepted file.</summary>
    public const int MaxFileBytes = 10 * 1024 * 1024;

    /// <summary>Initializes a new instance of the <see cref="CreateBulkImportCommandValidator"/> class.</summary>
    public CreateBulkImportCommandValidator()
    {
        _ = RuleFor(c => c.Entity).Must(e => BulkEntityRegistry.Find(e) is not null).WithMessage("The entity is not supported.").OverridePropertyName("entity");
        _ = RuleFor(c => c.Content).NotNull().WithMessage("A file is required.").OverridePropertyName("file");
        _ = RuleFor(c => c.Content!.Value.Length).LessThanOrEqualTo(MaxFileBytes).When(c => c.Content != null)
            .WithMessage("The file may not be larger than 10 MB.").OverridePropertyName("file");
        _ = RuleFor(c => c.FileName).NotEmpty().WithMessage("A file is required.").OverridePropertyName("file");
        _ = RuleFor(c => c.Delimiter).Must(v => v is null || BulkFileReader.Delimiters.Contains(v, StringComparer.Ordinal))
            .WithMessage("The delimiter is not supported.").OverridePropertyName("delimiter");
        _ = RuleFor(c => c.Encoding).Must(v => v is null || BulkFileReader.Encodings.Contains(v, StringComparer.Ordinal))
            .WithMessage("The encoding is not supported.").OverridePropertyName("encoding");
    }
}
