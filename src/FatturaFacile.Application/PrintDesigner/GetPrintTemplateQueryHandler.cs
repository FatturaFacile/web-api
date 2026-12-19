// <copyright file="GetPrintTemplateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Handles <see cref="GetPrintTemplateQuery"/>.</summary>
/// <param name="loader">The template loader.</param>
/// <param name="tree">The binding field tree.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetPrintTemplateQueryHandler(PrintTemplateLoader loader, PrintBindingFieldTree tree, PrintTemplatePresenter presenter)
    : IRequestHandler<GetPrintTemplateQuery, PrintTemplateDetailDto>
{
    /// <inheritdoc/>
    public Task<PrintTemplateDetailDto> Handle(GetPrintTemplateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PrintTemplateDetailDto> HandleCoreAsync(GetPrintTemplateQuery request, CancellationToken cancellationToken)
    {
        var template = await loader.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var state = await loader.StateAsync(template, cancellationToken).ConfigureAwait(false);
        var fields = await tree.ForDocumentTypeAsync(template.DocumentType, cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(state, fields, cancellationToken).ConfigureAwait(false);
    }
}
