// <copyright file="EnqueueOcrExtractionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OcrExtraction;
using FluentValidation;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Validates <see cref="EnqueueOcrExtractionCommand"/>.</summary>
public sealed class EnqueueOcrExtractionCommandValidator : AbstractValidator<EnqueueOcrExtractionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="EnqueueOcrExtractionCommandValidator"/> class.</summary>
    public EnqueueOcrExtractionCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.DmsDocumentId is null || command.DmsDocumentId == Guid.Empty)
            {
                context.AddFailure("dms_document_id", command.DmsDocumentId is null ? "The dms document id field is required." : "The dms document id field must be a valid UUID.");
            }

            if (command.DocumentCategory is { } category && !OcrDocumentCategories.All.Contains(category, StringComparer.Ordinal))
            {
                context.AddFailure("document_category", "The selected document category is invalid.");
            }
        });
    }
}
