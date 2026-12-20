// <copyright file="CaptureOcrDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Domain.OcrExtraction;
using FluentValidation;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Validates <see cref="CaptureOcrDocumentCommand"/>.</summary>
public sealed class CaptureOcrDocumentCommandValidator : AbstractValidator<CaptureOcrDocumentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CaptureOcrDocumentCommandValidator"/> class.</summary>
    public CaptureOcrDocumentCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var hasPages = command.Pages is { Count: > 0 };
            if (!hasPages)
            {
                DmsUploadRules.Check(command.File, required: true, OcrFileRules.CaptureFile, OcrFileRules.MaxKilobytes, context);
            }
            else if (command.Pages!.Count > OcrFileRules.MaxPages)
            {
                context.AddFailure("pages", string.Create(CultureInfo.InvariantCulture, $"The pages field must not have more than {OcrFileRules.MaxPages} items."));
            }
            else
            {
                for (var index = 0; index < command.Pages.Count; index++)
                {
                    OcrFileRules.CheckPage(command.Pages[index], string.Create(CultureInfo.InvariantCulture, $"pages.{index}"), context);
                }
            }

            if (command.DocumentCategory is { } category && !OcrDocumentCategories.All.Contains(category, StringComparer.Ordinal))
            {
                context.AddFailure("document_category", "The selected document category is invalid.");
            }

            DmsUploadRules.MaxLength(command.ClientReference, "client_reference", 120, context);
            DmsUploadRules.MaxLength(command.Device, "device", 120, context);
        });
    }
}
