// <copyright file="ValidatePrintTemplateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Handles <see cref="ValidatePrintTemplateQuery"/>.</summary>
/// <param name="validation">The template validation.</param>
/// <param name="texts">The texts.</param>
public sealed class ValidatePrintTemplateQueryHandler(PrintTemplateValidation validation, PrintDesignerTexts texts)
    : IRequestHandler<ValidatePrintTemplateQuery, PrintTemplateValidationDto>
{
    /// <inheritdoc/>
    public Task<PrintTemplateValidationDto> Handle(ValidatePrintTemplateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PrintTemplateValidationDto> HandleCoreAsync(ValidatePrintTemplateQuery request, CancellationToken cancellationToken)
    {
        var inspection = await validation.InspectAsync(PrintTemplateDraft.From(request.Input), cancellationToken).ConfigureAwait(false);
        return new PrintTemplateValidationDto
        {
            Valid = inspection.Valid,
            Violations = await texts.ViolationsAsync(inspection.Errors, cancellationToken).ConfigureAwait(false),
            Warnings = await texts.ViolationsAsync(inspection.Warnings, cancellationToken).ConfigureAwait(false),
            Compliance = inspection.Compliance,
        };
    }
}
