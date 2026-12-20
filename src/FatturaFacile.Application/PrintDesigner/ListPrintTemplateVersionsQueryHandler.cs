// <copyright file="ListPrintTemplateVersionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Handles <see cref="ListPrintTemplateVersionsQuery"/>.</summary>
/// <param name="loader">The template loader.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListPrintTemplateVersionsQueryHandler(PrintTemplateLoader loader, PrintTemplatePresenter presenter)
    : IRequestHandler<ListPrintTemplateVersionsQuery, IReadOnlyList<PrintTemplateVersionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PrintTemplateVersionDto>> Handle(ListPrintTemplateVersionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<PrintTemplateVersionDto>> HandleCoreAsync(ListPrintTemplateVersionsQuery request, CancellationToken cancellationToken)
    {
        var template = await loader.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var state = await loader.StateAsync(template, cancellationToken).ConfigureAwait(false);
        return presenter.Versions(state);
    }
}
