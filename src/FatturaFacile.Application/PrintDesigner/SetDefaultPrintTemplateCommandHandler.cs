// <copyright file="SetDefaultPrintTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Handles <see cref="SetDefaultPrintTemplateCommand"/>.</summary>
/// <param name="loader">The template loader.</param>
/// <param name="writer">The template writer.</param>
/// <param name="templates">The templates.</param>
/// <param name="presenter">The presenter.</param>
public sealed class SetDefaultPrintTemplateCommandHandler(
    PrintTemplateLoader loader,
    PrintTemplateWriter writer,
    IRepository<PrintDocumentTemplate> templates,
    PrintTemplatePresenter presenter)
    : IRequestHandler<SetDefaultPrintTemplateCommand, PrintTemplateDetailDto>
{
    /// <inheritdoc/>
    public Task<PrintTemplateDetailDto> Handle(SetDefaultPrintTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PrintTemplateDetailDto> HandleCoreAsync(SetDefaultPrintTemplateCommand request, CancellationToken cancellationToken)
    {
        var template = await loader.FindEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await writer.MakeDefaultAsync(template, cancellationToken).ConfigureAwait(false);
        templates.Update(template);
        var state = await loader.StateAsync(template, cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(state, bindingFields: null, cancellationToken).ConfigureAwait(false);
    }
}
