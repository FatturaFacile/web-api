// <copyright file="SavePrintTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Handles <see cref="SavePrintTemplateCommand"/>.</summary>
/// <param name="loader">The template loader.</param>
/// <param name="validation">The template validation.</param>
/// <param name="writer">The template writer.</param>
/// <param name="presenter">The presenter.</param>
public sealed class SavePrintTemplateCommandHandler(PrintTemplateLoader loader, PrintTemplateValidation validation, PrintTemplateWriter writer, PrintTemplatePresenter presenter)
    : IRequestHandler<SavePrintTemplateCommand, PrintTemplateDetailDto>
{
    /// <inheritdoc/>
    public Task<PrintTemplateDetailDto> Handle(SavePrintTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PrintTemplateDetailDto> HandleCoreAsync(SavePrintTemplateCommand request, CancellationToken cancellationToken)
    {
        var existing = request.Id is { } id ? await loader.FindEditableAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var draft = PrintTemplateDraft.From(request.Input);
        await validation.AssertCompliantAsync(draft, cancellationToken).ConfigureAwait(false);
        var state = await writer.PersistAsync(existing, draft, summary: null, cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(state, bindingFields: null, cancellationToken).ConfigureAwait(false);
    }
}
