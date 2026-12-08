// <copyright file="ImportSdiPassiveFileCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.PassiveInvoices;
using FluentValidation;

namespace FatturaFacile.Application.Sdi.Passive;

/// <summary>
/// Validates <see cref="ImportSdiPassiveFileCommand"/>.
/// </summary>
public sealed class ImportSdiPassiveFileCommandValidator : AbstractValidator<ImportSdiPassiveFileCommand>
{
    private static readonly string[] Extensions = [".xml", ".p7m"];
    private static readonly string[] Flags = ["1", "0", "true", "false"];

    /// <summary>
    /// Initializes a new instance of the <see cref="ImportSdiPassiveFileCommandValidator"/> class.
    /// </summary>
    public ImportSdiPassiveFileCommandValidator()
    {
        _ = RuleFor(c => c.Content)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The file field is required.")
            .Must(content => content!.Value.Length <= PassiveInvoiceFileLimits.MaxBytes)
            .WithMessage("The file field must not be greater than 10240 kilobytes.")
            .OverridePropertyName("file");
        _ = RuleFor(c => c.FileName)
            .Must(name => name is not null && Extensions.Contains(Path.GetExtension(name), StringComparer.OrdinalIgnoreCase))
            .WithMessage("The file field must have one of the following extensions: xml, p7m.")
            .When(c => c.Content is not null)
            .OverridePropertyName("file");
        _ = RuleFor(c => c.PreviewOnly)
            .Must(value => Flags.Contains(value!, StringComparer.OrdinalIgnoreCase))
            .WithMessage("The preview only field must be true or false.")
            .When(c => c.PreviewOnly is not null)
            .OverridePropertyName("preview_only");
    }
}
