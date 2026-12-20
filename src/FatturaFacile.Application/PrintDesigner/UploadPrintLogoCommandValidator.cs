// <copyright file="UploadPrintLogoCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Validates <see cref="UploadPrintLogoCommand"/>: the file must exist, fit the size limit and be a PNG, JPEG, GIF or SVG picture the renderers can draw.</summary>
public sealed class UploadPrintLogoCommandValidator : AbstractValidator<UploadPrintLogoCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UploadPrintLogoCommandValidator"/> class.</summary>
    public UploadPrintLogoCommandValidator()
    {
        _ = RuleFor(command => command).Custom((command, context) =>
        {
            if (command.Content.IsEmpty)
            {
                context.AddFailure("file", "The file field is required.");
            }
            else if (command.Content.Length > PrintLogoRules.MaxBytes)
            {
                context.AddFailure("file", "The file field must not be greater than 2048 kilobytes.");
            }
            else if (!HasKnownExtension(command.FileName))
            {
                context.AddFailure("file", "The file field must be a file of type: png, jpg, jpeg, gif, svg.");
            }
            else if (PrintLogoRules.Detect(command.Content.Span) is null || PrintImageDecoder.Decode(command.Content.Span) is null)
            {
                context.AddFailure("file", "The file field must be a valid image that can be printed.");
            }
        });
    }

    private static bool HasKnownExtension(string? fileName) =>
        PrintLogoRules.Extensions.Contains(Path.GetExtension(fileName ?? string.Empty).TrimStart('.'), StringComparer.OrdinalIgnoreCase);
}
