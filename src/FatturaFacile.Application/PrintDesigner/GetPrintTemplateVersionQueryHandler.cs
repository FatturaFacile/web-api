// <copyright file="GetPrintTemplateVersionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Handles <see cref="GetPrintTemplateVersionQuery"/>.</summary>
/// <param name="loader">The template loader.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetPrintTemplateVersionQueryHandler(PrintTemplateLoader loader, PrintTemplatePresenter presenter)
    : IRequestHandler<GetPrintTemplateVersionQuery, PrintTemplateVersionDetailDto>
{
    /// <inheritdoc/>
    public Task<PrintTemplateVersionDetailDto> Handle(GetPrintTemplateVersionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PrintTemplateVersionDetailDto> HandleCoreAsync(GetPrintTemplateVersionQuery request, CancellationToken cancellationToken)
    {
        var template = await loader.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var state = await loader.StateAsync(template, cancellationToken).ConfigureAwait(false);
        return presenter.Version(state, request.VersionNumber);
    }
}
