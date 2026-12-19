// <copyright file="ValidateSignatureFileQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Validates <see cref="ValidateSignatureFileQuery"/>.</summary>
public sealed class ValidateSignatureFileQueryValidator : AbstractValidator<ValidateSignatureFileQuery>
{
    /// <summary>The largest file in bytes (15 MiB).</summary>
    public const int MaxBytes = 15 * 1024 * 1024;

    /// <summary>Initializes a new instance of the <see cref="ValidateSignatureFileQueryValidator"/> class.</summary>
    public ValidateSignatureFileQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            if (query.File is not { } file)
            {
                context.AddFailure("file", "The file field is required.");
            }
            else if (file.Length > MaxBytes)
            {
                context.AddFailure("file", "The file field must not be greater than 15360 kilobytes.");
            }
            else if (SignedDocumentFormats.FromFileName(query.FileName) is null)
            {
                context.AddFailure("file", "The file field must be a file of type: pdf, p7m, p7s, p7, xml.");
            }
        });
    }
}
