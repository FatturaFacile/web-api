// <copyright file="ImportPaymentsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.PaymentImports;

/// <summary>
/// Validates <see cref="ImportPaymentsCommand"/> with the rules of Laravel "ImportPaymentsRequest": the file is required, is an
/// ".xml" or ".txt" file and is at most 10 MB.
/// </summary>
public sealed class ImportPaymentsCommandValidator : AbstractValidator<ImportPaymentsCommand>
{
    /// <summary>
    /// The largest file accepted, in bytes.
    /// </summary>
    public const int MaxBytes = 10 * 1024 * 1024;

    private static readonly string[] Extensions = [".xml", ".txt"];

    /// <summary>
    /// Initializes a new instance of the <see cref="ImportPaymentsCommandValidator"/> class.
    /// </summary>
    public ImportPaymentsCommandValidator()
    {
        _ = RuleFor(c => c.Content)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The file field is required.")
            .Must(content => System.Text.Encoding.UTF8.GetByteCount(content!) <= MaxBytes)
            .WithMessage("The file field must not be greater than 10240 kilobytes.")
            .OverridePropertyName("file");

        _ = When(c => c.Content is not null, () =>
            RuleFor(c => c.FileName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The file field must be a file.")
                .MaximumLength(PaymentImport.FileNameMaxLength)
                .WithMessage("The file name must not be greater than 255 characters.")
                .Must(name => Extensions.Contains(Path.GetExtension(name), StringComparer.OrdinalIgnoreCase))
                .WithMessage("The file field must be a file of type: xml, txt.")
                .OverridePropertyName("file"));
    }
}
